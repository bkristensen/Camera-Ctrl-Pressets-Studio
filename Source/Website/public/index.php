<?php
declare(strict_types=1);

require __DIR__ . '/../site.php';
require __DIR__ . '/../forms.php';
require __DIR__ . '/../guides.php';

$secure = isset($_SERVER['HTTPS']) && in_array(strtolower($_SERVER['HTTPS']), ['on', '1'], true);
$preview = PHP_SAPI === 'cli-server' && getenv('CCS_LOCAL_PREVIEW') === '1'
    && in_array(value($_SERVER, 'REMOTE_ADDR'), ['127.0.0.1', '::1'], true);
if (!$secure && !$preview) {
    http_response_code(403);
    exit('HTTPS is required.');
}
header("Content-Security-Policy: default-src 'self'; base-uri 'none'; frame-ancestors 'none'; form-action 'self'; object-src 'none'");
header('X-Content-Type-Options: nosniff');
header('Referrer-Policy: no-referrer');
header('Permissions-Policy: camera=(), microphone=(), geolocation=()');
if ($secure) {
    header('Strict-Transport-Security: max-age=31536000');
}
if (isset($_GET['image'])) {
    imageResponse(value($_GET, 'image'));
}

$autoload = __DIR__ . '/../vendor/autoload.php';
if (!is_file($autoload)) {
    http_response_code(503);
    exit('The site dependencies are unavailable.');
}
require $autoload;
$translations = require __DIR__ . '/../copy.php';
$requested = value($_GET, 'lang');
$accept = value($_SERVER, 'HTTP_ACCEPT_LANGUAGE');
$language = siteLanguage($translations, $requested, $accept);
$t = $translations[$language];
$page = value($_GET, 'page') ?: 'home';
$isGuide = isset(GUIDES[$page]);
$guideLanguage = $isGuide ? siteLanguage(LANGUAGES, $requested, $accept) : $language;
if ($isGuide && !documentPath($guideLanguage . '/' . GUIDES[$page])) {
    $guideLanguage = 'en';
}
$topic = value($_GET, 'topic');
$topic = in_array($topic, ['general', 'issue', 'feature'], true) ? $topic : 'general';
$desktop = $page === 'contact' && value($_GET, 'desktop') === '1';
$contactOptions = $page === 'contact' ? ['topic' => $topic] + ($desktop ? ['desktop' => '1'] : []) : [];
$formPages = [
    'contact' => 'contactOk', 'review' => 'reviewOk', 'releases' => 'subscribeOk',
    'confirm' => 'confirmOk', 'unsubscribe' => 'unsubscribeOk',
];
$isForm = isset($formPages[$page]);
$post = value($_SERVER, 'REQUEST_METHOD') === 'POST';
$error = $success = '';
$reviews = [];
$guide = '';
header('Vary: Accept-Language');
header('Content-Type: text/html; charset=UTF-8');
header('Content-Language: ' . $guideLanguage);

if ($post && !$isForm) {
    http_response_code(405);
    header('Allow: GET, HEAD');
    exit;
}
if ($isForm) {
    openSession($secure);
    if (!$post && ($_SESSION['notice'] ?? '') === $page) {
        $success = $t[$formPages[$page]];
        unset($_SESSION['notice']);
    }
    if ($post) {
        try {
            processForm($page, $language, $t);
            // Regenerate the form token to block an accidental replay of a successful submission.
            $_SESSION['csrf'] = bin2hex(random_bytes(32));
            $_SESSION['notice'] = $page;
            header('Location: ' . linkTo($page, $language, $contactOptions), true, 303);
            exit;
        } catch (FormError $problem) {
            $key = $problem->getMessage();
            $error = $t[$key];
            http_response_code(['limited' => 429, 'zipUnavailable' => 503][$key] ?? 400);
        } catch (Throwable $problem) {
            error_log('CCS ' . $page . ': ' . $problem::class);
            $error = $t['failed'];
            http_response_code(503);
        }
    }
    $csrf = $_SESSION['csrf'];
    session_write_close();
} elseif ($page === 'home' && getenv('CCS_DATABASE')) {
    try {
        $reviews = rows(database(), 'SELECT name, camera, video, message FROM reviews WHERE approved = 1
            AND (SELECT COUNT(*) FROM reviews WHERE approved = 1) >= 3 ORDER BY id DESC LIMIT 6')->fetchAll(PDO::FETCH_ASSOC);
    } catch (Throwable $problem) {
        error_log('CCS reviews: ' . $problem::class);
    }
} elseif ($isGuide) {
    $guide = renderGuide($page, $guideLanguage);
} elseif ($page !== 'privacy' && $page !== 'home') {
    http_response_code(404);
    $page = 'notFound';
}

$title = $page === 'home' ? 'Camera Control Studio' : $t[$page] . ' · Camera Control Studio';
require __DIR__ . '/../template.php';
