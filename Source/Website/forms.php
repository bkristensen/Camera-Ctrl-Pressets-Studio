<?php
declare(strict_types=1);

final class FormError extends RuntimeException {}

function openSession(bool $secure): void
{
    ini_set('session.use_strict_mode', '1');
    ini_set('session.use_only_cookies', '1');
    session_name($secure ? '__Host-ccs' : 'ccs-preview');
    session_set_cookie_params(['path' => '/', 'secure' => $secure, 'httponly' => true, 'samesite' => 'Lax']);
    session_start();
    header('Cache-Control: no-store');
    $_SESSION['csrf'] ??= bin2hex(random_bytes(32));
}

function field(string $key, int $max, bool $multiline = false, bool $required = true): string
{
    $value = trim(str_replace(["\r\n", "\r"], "\n", value($_POST, $key)));
    $invalidControls = $multiline ? '/[\x00-\x08\x0B-\x1F\x7F]/' : '/[\x00-\x1F\x7F]/';
    if (($required && $value === '') || !mb_check_encoding($value, 'UTF-8')
        || mb_strlen($value) > $max || preg_match($invalidControls, $value)) {
        throw new FormError('invalid');
    }
    return $value;
}

function email(): string
{
    $address = field('email', 254);
    if (!filter_var($address, FILTER_VALIDATE_EMAIL)) {
        throw new FormError('invalid');
    }
    return $address;
}

function limit(PDO $db, string $kind, string $identity, int $limit, int $seconds): void
{
    $key = getenv('CCS_SECRET') ?: '';
    if (strlen($key) < 32) {
        throw new RuntimeException('Set CCS_SECRET to at least 32 random characters.');
    }
    $now = time();
    $expires = $now - $now % $seconds + $seconds;
    $bucket = hash_hmac('sha256', "$kind:$expires:$identity", $key);
    $statement = rows($db, 'INSERT INTO limits VALUES (?, 1, ?)
        ON CONFLICT(bucket) DO UPDATE SET count = count + 1 WHERE count < ?', [$bucket, $expires, $limit]);
    if ($statement->rowCount() !== 1) {
        throw new FormError('limited');
    }
    if (random_int(1, 100) === 1) {
        rows($db, 'DELETE FROM limits WHERE expires <= ?', [$now]);
    }
}

function checkPost(): void
{
    if ((int) ($_SERVER['CONTENT_LENGTH'] ?? 0) > ZIP_LIMIT + 128 * 1024) {
        throw new FormError('zipInvalid');
    }
    if (!hash_equals($_SESSION['csrf'], value($_POST, 'csrf'))
        || value($_SERVER, 'HTTP_SEC_FETCH_SITE') === 'cross-site'
        || ($_POST['website'] ?? '') !== '') {
        throw new FormError('expired');
    }
}

function signedToken(string $action, string $lang, array $input): string
{
    $token = value($input, 'token');
    $signature = value($input, 'sig');
    if (!preg_match('/^[a-f0-9]{64}$/D', $token)
        || !hash_equals(hash_hmac('sha256', "$action:$token", getenv('CCS_SECRET') ?: ''), $signature)) {
        throw new FormError('expired');
    }
    // Validate the site and signing configuration before accepting a link.
    listActionUrl($action, $lang, $token);
    return $token;
}

function processForm(string $page, string $lang, array $copy): void
{
    checkPost();
    $db = database();
    $ip = value($_SERVER, 'REMOTE_ADDR');
    limit($db, $page . '-ip', $ip, $page === 'contact' ? 5 : 10, 3600);

    switch ($page) {
        case 'contact':
            limit($db, 'contact-total', 'all', 50, 3600);
            $address = email();
            $subject = field('subject', 120);
            $message = field('message', 4000, true);
            sendMail(OWNER, 'Camera Control Studio · ' . $subject, $message, $address, supportZip());
            break;
        case 'review':
            limit($db, 'review-total', 'all', 50, 3600);
            if (value($_POST, 'publish') !== 'yes') {
                throw new FormError('invalid');
            }
            rows($db, 'INSERT INTO reviews (name, camera, video, message) VALUES (?, ?, ?, ?)',
                [field('name', 80, required: false), field('camera', 100), field('video', 100), field('message', 1200, true)]);
            break;
        case 'releases':
            $address = email();
            limit($db, 'confirmation-address', strtolower($address), 2, 86400);
            $existing = rows($db, 'SELECT confirmed FROM subscribers WHERE email = ?', [$address])->fetchColumn();
            if ($existing) {
                break;
            }
            limit($db, 'confirmation-total', 'all', 50, 3600);
            $token = bin2hex(random_bytes(32));
            rows($db, 'INSERT INTO subscribers VALUES (?, ?, ?, ?, 0) ON CONFLICT(email) DO UPDATE SET
                locale = excluded.locale, token = excluded.token, created = excluded.created WHERE confirmed = 0',
                [$address, $lang, $token, time()]);
            sendMail($address, $copy['confirmTitle'], $copy['confirmMail'] . "\n\n" . listActionUrl('confirm', $lang, $token));
            break;
        case 'confirm':
            $token = signedToken($page, $lang, $_POST);
            $result = rows($db, 'UPDATE subscribers SET confirmed = 1 WHERE token = ? AND (confirmed = 1 OR created >= ?)',
                [$token, time() - 86400]);
            if ($result->rowCount() !== 1) {
                throw new FormError('expired');
            }
            break;
        case 'unsubscribe':
            rows($db, 'DELETE FROM subscribers WHERE token = ?', [signedToken($page, $lang, $_POST)]);
            break;
    }
}

function supportZip(): ?string
{
    $upload = $_FILES['archive'] ?? [];
    if (($upload['error'] ?? UPLOAD_ERR_NO_FILE) === UPLOAD_ERR_NO_FILE) {
        return null;
    }
    $file = value($upload, 'tmp_name');
    if (($upload['error'] ?? null) !== UPLOAD_ERR_OK || !is_uploaded_file($file)
        || !str_ends_with(strtolower(value($upload, 'name')), '.zip')
        || filesize($file) > ZIP_LIMIT || file_get_contents($file, false, null, 0, 4) !== "PK\x03\x04") {
        throw new FormError('zipInvalid');
    }

    $source = new ZipArchive();
    if ($source->open($file, ZipArchive::CHECKCONS | ZipArchive::RDONLY) !== true) {
        throw new FormError('zipInvalid');
    }
    $path = tempnam(sys_get_temp_dir(), 'ccs-');
    try {
        if ($path === false) {
            throw new RuntimeException('Temporary ZIP unavailable.');
        }
        $clean = new ZipArchive();
        if ($clean->open($path, ZipArchive::OVERWRITE) !== true) {
            throw new RuntimeException('Could not rebuild ZIP.');
        }
        try {
            copySupportEntries($source, $clean);
        } catch (Throwable $problem) {
            $clean->unchangeAll();
            $clean->close();
            throw $problem;
        }
        if (!$clean->close()) {
            throw new RuntimeException('Could not close rebuilt ZIP.');
        }
        $archive = file_get_contents($path, false, null, 0, ZIP_LIMIT + 1);
        if ($archive === false || strlen($archive) > ZIP_LIMIT) {
            throw new FormError('zipInvalid');
        }
        scanSupportZip($archive);
        return $archive;
    } finally {
        $source->close();
        if ($path !== false && is_file($path)) {
            unlink($path);
        }
    }
}

function copySupportEntries(ZipArchive $source, ZipArchive $clean): void
{
    if ($source->numFiles < 1 || $source->numFiles > 64) {
        throw new FormError('zipInvalid');
    }
    $seen = [];
    $total = 0;
    for ($index = 0; $index < $source->numFiles; $index++) {
        $entry = $source->statIndex($index);
        if ($entry === false) {
            throw new FormError('zipInvalid');
        }
        $name = $entry['name'];
        $key = strtolower($name);
        $total += $entry['size'];
        if (isset($seen[$key]) || $total > 24 * 1024 * 1024 || $entry['size'] > ZIP_LIMIT
            || ($entry['encryption_method'] ?? -1) !== ZipArchive::EM_NONE
            || !in_array($entry['comp_method'], [ZipArchive::CM_STORE, ZipArchive::CM_DEFLATE], true)
            || !$source->getExternalAttributesIndex($index, $system, $attributes)
            || ($system === ZipArchive::OPSYS_UNIX && !in_array(($attributes >> 16) & 0170000, [0, 0100000], true))
            || !preg_match('~^(?:screenshot\.png|(?:profiles|window)\.json|system-report\.log|Logs/(?:(?:Source-[0-9]+|Reported-error)/)?[a-z0-9_][a-z0-9_. -]{0,150}\.log)$~iD', $name)
            || preg_match('/^(?:con|prn|aux|nul|com[0-9]|lpt[0-9])[ .]/i', basename($name))) {
            throw new FormError('zipInvalid');
        }
        $seen[$key] = true;
        $data = $source->getFromIndex($index, $entry['size'] + 1);
        if ($data === false || strlen($data) !== $entry['size']
            || hash('crc32b', $data) !== sprintf('%08x', $entry['crc'])) {
            throw new FormError('zipInvalid');
        }
        if ($key === 'screenshot.png') {
            $image = @getimagesizefromstring($data);
            if (($image[2] ?? null) !== IMAGETYPE_PNG || $image[0] * $image[1] > 16000000) {
                throw new FormError('zipInvalid');
            }
        } elseif (!mb_check_encoding($data, 'UTF-8') || str_contains($data, "\0")) {
            throw new FormError('zipInvalid');
        }
        if (!$clean->addFromString($name, $data)) {
            throw new RuntimeException('Could not add ZIP entry.');
        }
    }
}

function scanSupportZip(string $archive): void
{
    $socket = getenv('CCS_CLAMD_SOCKET') ?: '';
    if (str_starts_with($socket, '/')) {
        $socket = 'unix://' . $socket;
    } elseif (!preg_match('~^tcp://127\.0\.0\.1:[1-9][0-9]{0,4}$~D', $socket)) {
        throw new FormError('zipUnavailable');
    }
    $connection = @stream_socket_client($socket, $errno, $error, 3);
    if ($connection === false) {
        throw new FormError('zipUnavailable');
    }
    try {
        stream_set_timeout($connection, 8);
        scanWrite($connection, "zINSTREAM\0");
        foreach (str_split($archive, 65536) as $chunk) {
            scanWrite($connection, pack('N', strlen($chunk)) . $chunk);
        }
        scanWrite($connection, pack('N', 0));
        $result = stream_get_line($connection, 1024, "\0");
        if (is_string($result) && str_ends_with($result, ' FOUND')) {
            throw new FormError('zipInvalid');
        }
        if ($result !== 'stream: OK') {
            throw new FormError('zipUnavailable');
        }
    } finally {
        fclose($connection);
    }
}

function scanWrite($connection, string $bytes): void
{
    if (@fwrite($connection, $bytes) !== strlen($bytes)) {
        throw new FormError('zipUnavailable');
    }
}
