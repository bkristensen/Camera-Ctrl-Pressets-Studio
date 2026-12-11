<?php
declare(strict_types=1);

const REPO = 'https://github.com/bkristensen/Camera-Ctrl-Pressets-Studio';
const STORE = 'https://apps.microsoft.com/detail/9mt38s8kmwlv';
const OWNER = 'kontakt@briankristensen.dk';
const DOCS = __DIR__ . '/../docs';
const ZIP_LIMIT = 8 * 1024 * 1024;
const GUIDES = [
    'setup' => 'SETUP.md', 'daily' => 'DAILY-USE.md', 'hardware' => 'HARDWARE-TEST.md',
    'troubleshooting' => 'TROUBLESHOOTING.md',
];
const LANGUAGES = [
    'en' => 'English', 'da' => 'Dansk', 'de' => 'Deutsch', 'sv' => 'Svenska', 'nb' => 'Norsk',
    'fi' => 'Suomi', 'es' => 'Español', 'fr' => 'Français', 'pt' => 'Português', 'id' => 'Bahasa Indonesia',
    'ar' => 'العربية', 'bn' => 'বাংলা', 'hi' => 'हिन्दी', 'ur' => 'اردو', 'zh' => '中文',
];

function e(string $value): string
{
    return htmlspecialchars($value, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
}

function value(array $source, string $key): string
{
    return is_string($source[$key] ?? null) ? $source[$key] : '';
}

function siteLanguage(array $supported, string $explicit, string $accept): string
{
    if (isset($supported[$explicit])) {
        return $explicit;
    }
    $preferences = [];
    foreach (explode(',', substr($accept, 0, 2048)) as $part) {
        if (preg_match('/^\s*([a-z]{2,3})(?:-[a-z0-9]+)*(?:\s*;\s*q=(0(?:\.\d{0,3})?|1(?:\.0{0,3})?))?\s*$/iD', $part, $match)) {
            $code = strtolower($match[1]);
            $quality = (float) ($match[2] ?? 1);
            if ($quality > 0 && isset($supported[$code])) {
                $preferences[$code] = max($quality, $preferences[$code] ?? 0);
            }
        }
    }
    arsort($preferences, SORT_NUMERIC);
    return array_key_first($preferences) ?? 'en';
}

function linkTo(string $page, string $language, array $extras = []): string
{
    return 'index.php?' . http_build_query(['page' => $page, 'lang' => $language] + $extras, '', '&', PHP_QUERY_RFC3986);
}

function siteBase(): string
{
    $base = rtrim(getenv('CCS_SITE_URL') ?: '', '/');
    if (!preg_match('~^https://[a-z0-9.-]+(?::[0-9]+)?(?:/[a-z0-9_-]+)*$~iD', $base)) {
        throw new RuntimeException('CCS_SITE_URL must be the public HTTPS address.');
    }
    return $base . '/';
}

function database(): PDO
{
    $path = getenv('CCS_DATABASE');
    if (!$path || !is_dir(dirname($path))) {
        throw new RuntimeException('Set CCS_DATABASE to a file in a private directory.');
    }
    $directory = realpath(dirname($path));
    $documentRoot = realpath(__DIR__ . '/public');
    $pathKey = strtolower(str_replace('\\', '/', $directory ?: '') . '/');
    $rootKey = strtolower(str_replace('\\', '/', $documentRoot ?: '') . '/');
    if (str_starts_with($pathKey, $rootKey) || is_link($path)) {
        throw new RuntimeException('The database must be outside the document root.');
    }
    $db = new PDO('sqlite:' . $directory . DIRECTORY_SEPARATOR . basename($path));
    $db->exec('PRAGMA busy_timeout = 5000; PRAGMA foreign_keys = ON;');
    $db->exec('CREATE TABLE IF NOT EXISTS reviews (
        id INTEGER PRIMARY KEY, name TEXT NOT NULL, camera TEXT NOT NULL, video TEXT NOT NULL,
        message TEXT NOT NULL, approved INTEGER NOT NULL DEFAULT 0, notified INTEGER NOT NULL DEFAULT 0
    );
    CREATE TABLE IF NOT EXISTS limits (
        bucket TEXT PRIMARY KEY, count INTEGER NOT NULL, expires INTEGER NOT NULL
    );
    CREATE TABLE IF NOT EXISTS subscribers (
        email TEXT PRIMARY KEY COLLATE NOCASE, locale TEXT NOT NULL, token TEXT NOT NULL UNIQUE,
        created INTEGER NOT NULL, confirmed INTEGER NOT NULL DEFAULT 0
    );
    CREATE TABLE IF NOT EXISTS deliveries (
        release TEXT NOT NULL, email TEXT NOT NULL COLLATE NOCASE,
        PRIMARY KEY (release, email)
    );');
    return $db;
}

function rows(PDO $db, string $sql, array $args = []): PDOStatement
{
    $statement = $db->prepare($sql);
    $statement->execute($args);
    return $statement;
}

function sendMail(string $to, string $subject, string $body, ?string $reply = null, ?string $zip = null, ?string $unsubscribe = null): void
{
    $mailer = new PHPMailer\PHPMailer\PHPMailer(true);
    $mailer->isSMTP();
    $mailer->Host = getenv('CCS_SMTP_HOST') ?: throw new RuntimeException('Set CCS_SMTP_HOST.');
    $mailer->Port = (int) (getenv('CCS_SMTP_PORT') ?: 587);
    $mailer->SMTPAuth = true;
    $mailer->Username = getenv('CCS_SMTP_USER') ?: throw new RuntimeException('Set CCS_SMTP_USER.');
    $mailer->Password = getenv('CCS_SMTP_PASSWORD') ?: throw new RuntimeException('Set CCS_SMTP_PASSWORD.');
    $mailer->SMTPSecure = $mailer->Port === 465 ? $mailer::ENCRYPTION_SMTPS : $mailer::ENCRYPTION_STARTTLS;
    $mailer->Timeout = 12;
    $mailer->CharSet = 'UTF-8';
    $mailer->setFrom(getenv('CCS_MAIL_FROM') ?: OWNER, 'Camera Control Studio');
    $mailer->addAddress($to);
    if ($reply !== null) {
        $mailer->addReplyTo($reply);
    }
    if ($zip !== null) {
        $mailer->addStringAttachment($zip, 'CameraControlStudio-support.zip', 'base64', 'application/zip');
    }
    if ($unsubscribe !== null) {
        $mailer->addCustomHeader('List-Unsubscribe', '<' . $unsubscribe . '>');
    }
    $mailer->Subject = $subject;
    $mailer->Body = $body;
    $mailer->send();
}

function listActionUrl(string $action, string $lang, string $token): string
{
    $key = getenv('CCS_SECRET') ?: '';
    if (strlen($key) < 32) {
        throw new RuntimeException('Set CCS_SECRET to at least 32 random characters.');
    }
    $signature = hash_hmac('sha256', $action . ':' . $token, $key);
    return siteBase() . linkTo($action, $lang, ['token' => $token, 'sig' => $signature]);
}
