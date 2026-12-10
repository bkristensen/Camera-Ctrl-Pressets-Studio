<?php
declare(strict_types=1);

if (PHP_SAPI !== 'cli') {
    http_response_code(404);
    exit;
}

require __DIR__ . '/site.php';
require __DIR__ . '/vendor/autoload.php';

$command = $argv[1] ?? '';
$argument = $argv[2] ?? '';
$translations = require __DIR__ . '/copy.php';

try {
    $db = database();
    $lock = fopen(getenv('CCS_DATABASE') . '.maintenance.lock', 'c');
    if (!$lock || !flock($lock, LOCK_EX | LOCK_NB)) {
        throw new RuntimeException('Another maintenance command is running.');
    }

    switch ($command) {
        case 'reviews':
            foreach (rows($db, 'SELECT * FROM reviews WHERE approved = 0 ORDER BY id') as $review) {
                printf("#%d · %s · %s · %s\n%s\n\n", $review['id'], $review['name'], $review['camera'], $review['video'], $review['message']);
            }
            break;
        case 'approve':
        case 'delete':
            if (!ctype_digit($argument) || (int) $argument < 1) {
                throw new RuntimeException('Supply the review ID.');
            }
            $sql = $command === 'approve' ? 'UPDATE reviews SET approved = 1 WHERE id = ?' : 'DELETE FROM reviews WHERE id = ?';
            $result = rows($db, $sql, [(int) $argument]);
            printf("%d review updated.\n", $result->rowCount());
            break;
        case 'notify':
            $reviews = rows($db, 'SELECT id FROM reviews WHERE notified = 0 ORDER BY id LIMIT 100')->fetchAll(PDO::FETCH_COLUMN);
            foreach ($reviews as $id) {
                sendMail(OWNER, 'Ny anmeldelse af Camera Control Studio',
                    "Anmeldelse #$id er gemt. Kør php manage.php reviews for at læse afventende anmeldelser.");
                rows($db, 'UPDATE reviews SET notified = 1 WHERE id = ?', [$id]);
            }
            break;
        case 'prune':
            rows($db, 'DELETE FROM limits WHERE expires <= ?', [time()]);
            rows($db, 'DELETE FROM subscribers WHERE confirmed = 0 AND created < ?', [time() - 86400]);
            rows($db, 'DELETE FROM deliveries WHERE email NOT IN (SELECT email FROM subscribers)');
            break;
        case 'release':
            if (!preg_match('/^v?[0-9]+\.[0-9]+\.[0-9]+$/D', $argument)) {
                throw new RuntimeException('Supply the exact GitHub tag, for example v1.2.0.');
            }
            $release = ltrim($argument, 'v');
            $query = 'SELECT email FROM subscribers WHERE confirmed = 1
                AND NOT EXISTS (SELECT 1 FROM deliveries WHERE release = ? AND deliveries.email = subscribers.email)';
            $recipients = rows($db, $query, [$release])->fetchAll(PDO::FETCH_COLUMN);
            $notes = REPO . '/releases/tag/' . rawurlencode($argument);
            printf("Release %s · %d pending recipients\n%s\n", $release, count($recipients), $notes);
            if (($argv[3] ?? '') !== '--send') {
                break;
            }
            foreach ($recipients as $email) {
                $subscriber = rows($db, 'SELECT * FROM subscribers WHERE confirmed = 1 AND email = ?', [$email])->fetch(PDO::FETCH_ASSOC);
                if (!$subscriber) {
                    continue;
                }
                $lang = $subscriber['locale'];
                $copy = $translations[$lang] ?? $translations['en'];
                $subject = sprintf($copy['releaseSubject'], $release);
                $unsubscribe = listActionUrl('unsubscribe', $lang, $subscriber['token']);
                $body = $subject . "\n\n" . $copy['releaseNotes'] . ': ' . $notes
                    . "\n" . $copy['install'] . ': ' . STORE . "\n\n" . $copy['unsubscribe'] . ': ' . $unsubscribe;
                sendMail($email, $subject, $body, unsubscribe: $unsubscribe);
                rows($db, 'INSERT INTO deliveries VALUES (?, ?)', [$release, $email]);
            }
            break;
        default:
            throw new RuntimeException('Commands: reviews, approve ID, delete ID, notify, prune, release TAG [--send].');
    }
} catch (Throwable $problem) {
    // Transport errors can contain email addresses or server details.
    $message = $problem::class === RuntimeException::class ? $problem->getMessage() : $problem::class;
    fwrite(STDERR, "CCS: $message\n");
    exit(1);
}
