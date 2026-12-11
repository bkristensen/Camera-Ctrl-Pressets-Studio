<?php
$navigationLanguage = $isGuide ? $guideLanguage : siteLanguage(LANGUAGES, $requested, $accept);
$url = static fn(string $target): string => e(linkTo($target,
    $target === 'home' || isset(GUIDES[$target]) ? $navigationLanguage : $language));
$label = static fn(string $key): string => e($t[$key]);
$input = static fn(string $key, string $fallback = ''): string => e($post ? value($_POST, $key) : $fallback);
$rtl = in_array($guideLanguage, ['ar', 'ur'], true);
$guideNames = ['setup', 'daily', 'hardware'];
$pickerLanguage = $page === 'home' ? $navigationLanguage : $guideLanguage;
$pickers = $isGuide || $page === 'home' ? LANGUAGES : array_intersect_key(LANGUAGES, $translations);
?>
<!doctype html>
<html lang="<?= e($guideLanguage) ?>" dir="<?= $rtl ? 'rtl' : 'ltr' ?>">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <meta name="description" content="<?= $label('intro') ?>">
    <title><?= e($title) ?></title>
    <link rel="stylesheet" href="assets/site.css">
    <script src="assets/site.js" defer></script>
</head>
<body>
<a class="skip" href="#content"><?= $label('skip') ?></a>
<?php if (!$desktop): ?>
    <header class="top shell" lang="<?= e($language) ?>" dir="ltr">
        <a class="brand" href="<?= $url('home') ?>"><span class="brand-mark" aria-hidden="true"></span>Camera Control Studio</a>
        <nav>
            <a href="<?= $url('setup') ?>"<?= $page === 'setup' ? ' aria-current="page"' : '' ?>><?= $label('setup') ?></a>
            <a href="<?= $url('daily') ?>"<?= $page === 'daily' ? ' aria-current="page"' : '' ?>><?= $label('daily') ?></a>
            <a href="<?= $url('hardware') ?>"<?= $page === 'hardware' ? ' aria-current="page"' : '' ?>><?= $label('hardware') ?></a>
            <a href="<?= $url('contact') ?>"<?= $page === 'contact' ? ' aria-current="page"' : '' ?>><?= $label('contact') ?></a>
        </nav>
        <?php if (!in_array($page, ['confirm', 'unsubscribe'], true)): ?>
            <details class="language">
                <summary aria-label="<?= $label('language') ?>"><?= e($pickers[$pickerLanguage]) ?></summary>
                <div>
                    <?php foreach ($pickers as $code => $name): ?>
                        <a lang="<?= e($code) ?>" href="<?= e(linkTo($page, $code, $contactOptions)) ?>"<?= $code === $pickerLanguage ? ' aria-current="page"' : '' ?>><?= e($name) ?></a>
                    <?php endforeach; ?>
                </div>
            </details>
        <?php endif; ?>
    </header>
<?php endif; ?>
<main id="content" class="shell">
<?php if ($page === 'home'): ?>
    <section class="hero">
        <div class="hero-copy">
            <p class="platform"><?= $label('platform') ?></p>
            <h1><?= $label('headline') ?></h1>
            <p class="intro"><?= $label('intro') ?></p>
            <div class="hero-actions">
                <a class="primary" href="<?= e(STORE) ?>"><?= $label('install') ?> <span aria-hidden="true">↗</span></a>
                <a href="<?= $url('hardware') ?>"><?= $label('check') ?></a>
            </div>
        </div>
        <?php
        $demoTranslations = require __DIR__ . '/demo-copy.php';
        $demoCopy = $demoTranslations[$navigationLanguage] ?? $demoTranslations['en'];
        $demoLabel = static fn(string $key): string => e($demoCopy[$key]);
        $demoDirection = in_array($navigationLanguage, ['ar', 'ur'], true) ? 'rtl' : 'ltr';
        $views = ['wide', 'lectern', 'close', 'table', 'cafe', 'table-speaker', 'speaker-cafe', 'flower', 'screen'];
        ?>
        <figure class="demo" lang="<?= e($navigationLanguage) ?>" dir="<?= $demoDirection ?>" data-demo>
            <div data-demo-interactive hidden>
                <div class="viewfinder">
                    <img src="assets/meeting.webp" alt="<?= $demoLabel('alt') ?>" width="1280" height="721" fetchpriority="high">
                    <span class="frame" aria-hidden="true"></span>
                </div>
                <div class="demo-controls">
                    <div class="demo-toolbar">
                        <span id="demo-caption"><?= $demoLabel('demo') ?></span>
                        <button class="play" type="button" data-play aria-label="<?= $demoLabel('play') ?>">↻</button>
                    </div>
                    <div class="demo-views" role="group" aria-labelledby="demo-caption">
                        <?php foreach ($views as $view): ?>
                            <button type="button" data-view="<?= e($view) ?>" aria-pressed="<?= $view === 'wide' ? 'true' : 'false' ?>"><?= $demoLabel($view) ?></button>
                        <?php endforeach; ?>
                    </div>
                </div>
            </div>
            <div class="demo-gallery" data-demo-gallery>
                <?php foreach ($views as $view): ?>
                    <figure>
                        <img src="assets/demo/<?= e($view) ?>.jpg" alt="<?= $view === 'wide' ? $demoLabel('alt') : '' ?>"
                            width="480" height="270">
                        <figcaption><?= $demoLabel($view) ?></figcaption>
                    </figure>
                <?php endforeach; ?>
            </div>
            <figcaption class="demo-note"><?= $demoLabel('note') ?></figcaption>
        </figure>
    </section>
    <section class="features">
        <article><h2><?= $label('useTitle') ?></h2><p><?= $label('useText') ?></p></article>
        <article><h2><?= $label('presetTitle') ?></h2><p><?= $label('presetText') ?></p>
            <details><summary><?= $label('pt') ?></summary><p><?= $label('ptText') ?></p></details>
        </article>
        <article><h2><?= $label('compatTitle') ?></h2><p><?= $label('compatText') ?></p>
            <details><summary><?= $label('ep') ?></summary><p><?= $label('epText') ?></p></details>
        </article>
    </section>
    <section class="start">
        <div>
            <h2><?= $label('guideTitle') ?></h2>
            <?php foreach ($guideNames as $name): ?>
                <a class="guide-link" href="<?= $url($name) ?>">
                    <strong><?= $label($name) ?></strong>
                    <span><?= $label($name . 'Text') ?></span><span class="arrow" aria-hidden="true">↗</span>
                </a>
            <?php endforeach; ?>
        </div>
        <?php if ($screenshot = latestScreenshot($language)): ?>
            <img class="app-shot" src="index.php?image=<?= e(rawurlencode($screenshot)) ?>" alt="<?= $label('appAlt') ?>" loading="lazy">
        <?php endif; ?>
    </section>
    <?php if ($reviews): ?>
        <section class="reviews">
            <h2><?= $label('reviews') ?></h2>
            <div class="review-grid">
                <?php foreach ($reviews as $review): ?>
                    <figure>
                        <blockquote><p><?= e($review['message']) ?></p></blockquote>
                        <figcaption><?= e($review['name'] ?: $t['anonymous']) ?><br><span><?= e($review['camera'] . ' · ' . $review['video']) ?></span></figcaption>
                    </figure>
                <?php endforeach; ?>
            </div>
        </section>
    <?php endif; ?>
<?php elseif ($isGuide): ?>
    <article class="document" lang="<?= e($guideLanguage) ?>">
        <?= $guide ?>
        <?php if ($page === 'hardware'): ?>
            <p lang="<?= e($language) ?>"><a href="<?= e(linkTo('contact', $language, ['topic' => 'issue'])) ?>"><?= $label('contact') ?></a> · <a href="<?= $url('review') ?>"><?= $label('review') ?></a></p>
        <?php endif; ?>
    </article>
<?php else: ?>
    <section class="document<?= $isForm ? ' form-page' : '' ?>">
        <h1><?= $label($page) ?></h1>
        <?php if ($error): ?><p class="notice error" role="alert"><?= e($error) ?></p><?php endif; ?>
        <?php if ($success): ?><p class="notice" role="status"><?= e($success) ?></p><?php endif; ?>
        <?php if ($page === 'privacy'): ?>
            <p><?= $label('privacyContact') ?></p><p><?= $label('privacyReview') ?></p>
            <p><?= $label('privacyList') ?></p><p><?= $label('privacyLimits') ?></p>
        <?php elseif ($isForm && !$success): ?>
            <?php if (isset($t[$page . 'Intro'])): ?><p class="form-intro"><?= $label($page . 'Intro') ?></p><?php endif; ?>
            <?php if ($page === 'contact'): ?>
                <nav class="topics" aria-label="<?= $label('topic') ?>">
                    <?php foreach (['general', 'issue', 'feature'] as $choice): ?>
                        <a href="<?= e(linkTo($page, $language, ['topic' => $choice] + ($desktop ? ['desktop' => '1'] : []))) ?>"<?= $choice === $topic ? ' aria-current="page"' : '' ?>><?= $label($choice) ?></a>
                    <?php endforeach; ?>
                </nav>
            <?php endif; ?>
            <form method="post" action="<?= e(linkTo($page, $language, $contactOptions)) ?>"<?= $page === 'contact' ? ' enctype="multipart/form-data"' : '' ?>>
                <input type="hidden" name="csrf" value="<?= e($csrf) ?>">
                <div hidden><label>Website <input name="website" type="text" tabindex="-1" autocomplete="off"></label></div>
                <?php if ($page === 'contact' || $page === 'releases'): ?>
                    <label><?= $label('email') ?><input type="email" name="email" autocomplete="email" maxlength="254" value="<?= $input('email') ?>" required></label>
                <?php endif; ?>
                <?php if ($page === 'contact'): ?>
                    <label><?= $label('subject') ?><input name="subject" maxlength="120" value="<?= $input('subject', $t[$topic]) ?>" required></label>
                    <label><?= $label('message') ?><textarea name="message" rows="7" maxlength="4000" required><?= $input('message', $topic === 'general' ? '' : $t[$topic . 'Body']) ?></textarea></label>
                    <label><?= $label('archive') ?><input name="archive" type="file" accept=".zip,application/zip" aria-describedby="zip-note"<?= $desktop ? ' data-desktop-archive' : '' ?>></label>
                    <p class="field-note" id="zip-note"><?= $label('zipHelp') ?><?= $post ? ' ' . $label('zipRetry') : '' ?></p>
                <?php elseif ($page === 'review'): ?>
                    <label><?= $label('name') ?><input name="name" maxlength="80" value="<?= $input('name') ?>"></label>
                    <label><?= $label('camera') ?><input name="camera" maxlength="100" value="<?= $input('camera') ?>" required></label>
                    <label><?= $label('video') ?><input name="video" maxlength="100" value="<?= $input('video') ?>" required></label>
                    <label><?= $label('message') ?><textarea name="message" rows="6" maxlength="1200" required><?= $input('message') ?></textarea></label>
                    <label class="checkbox"><input type="checkbox" name="publish" value="yes"<?= value($_POST, 'publish') === 'yes' ? ' checked' : '' ?> required><?= $label('consent') ?></label>
                <?php elseif ($page === 'confirm' || $page === 'unsubscribe'): ?>
                    <input type="hidden" name="token" value="<?= e(value($post ? $_POST : $_GET, 'token')) ?>">
                    <input type="hidden" name="sig" value="<?= e(value($post ? $_POST : $_GET, 'sig')) ?>">
                <?php endif; ?>
                <?php $button = ['contact' => 'send', 'releases' => 'subscribe'][$page] ?? $page; ?>
                <button class="primary" type="submit"><?= $label($button) ?></button>
            </form>
        <?php endif; ?>
    </section>
<?php endif; ?>
</main>
<?php if (!$desktop): ?>
    <footer class="footer shell" lang="<?= e($language) ?>" dir="ltr">
        <span>Camera Control Studio · Brian Kristensen</span>
        <nav>
            <a href="<?= $url('review') ?>"><?= $label('review') ?></a>
            <a href="<?= $url('releases') ?>"><?= $label('releases') ?></a>
            <a href="<?= $url('privacy') ?>"><?= $label('privacy') ?></a>
            <a href="<?= e(REPO) ?>"><?= $label('source') ?></a>
        </nav>
    </footer>
<?php endif; ?>
</body>
</html>
