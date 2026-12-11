<?php
declare(strict_types=1);

use League\CommonMark\Environment\Environment;
use League\CommonMark\Extension\CommonMark\CommonMarkCoreExtension;
use League\CommonMark\Extension\GithubFlavoredMarkdownExtension;
use League\CommonMark\Extension\HeadingPermalink\HeadingPermalinkExtension;
use League\CommonMark\MarkdownConverter;

function documentPath(string $relative): ?string
{
    if (str_contains($relative, "\0")) {
        return null;
    }
    $root = realpath(DOCS);
    $file = realpath(DOCS . '/' . $relative);
    return $root && $file && str_starts_with($file, $root . DIRECTORY_SEPARATOR) && is_file($file) ? $file : null;
}

function imageResponse(string $relative): never
{
    $path = str_starts_with($relative, 'images/') ? documentPath($relative) : null;
    $types = ['png' => 'image/png', 'jpg' => 'image/jpeg', 'jpeg' => 'image/jpeg', 'webp' => 'image/webp'];
    $type = $path ? ($types[strtolower(pathinfo($path, PATHINFO_EXTENSION))] ?? null) : null;
    $root = realpath(DOCS . '/images');
    if (!$type || !$root || !str_starts_with($path, $root . DIRECTORY_SEPARATOR)) {
        http_response_code(404);
        exit;
    }
    header('Content-Type: ' . $type);
    header('Cache-Control: public, max-age=3600');
    readfile($path);
    exit;
}

function guideUrl(string $url, string $locale): string
{
    if ($url === '' || str_starts_with($url, '#') || preg_match('~^(?:[a-z][a-z0-9+.-]*:|//)~i', $url)) {
        return $url;
    }
    [$path, $fragment] = array_pad(explode('#', $url, 2), 2, null);
    $raw = rawurldecode($path);
    if (str_contains($raw, "\0")) {
        return '#';
    }
    $file = documentPath($locale . '/' . $raw);
    if ($file === null) {
        return REPO . '/tree/main/Source/docs/' . rawurlencode($locale);
    }
    $relative = str_replace('\\', '/', substr($file, strlen((string) realpath(DOCS)) + 1));
    $anchor = $fragment === null ? '' : '#' . $fragment;
    if (str_starts_with($relative, 'images/') && preg_match('/\.(?:png|jpe?g|webp)$/iD', $relative)) {
        return 'index.php?image=' . rawurlencode($relative);
    }
    [$directory, $name] = array_pad(explode('/', $relative, 2), 2, '');
    $page = array_search($name, GUIDES, true);
    if ($page !== false && isset(LANGUAGES[$directory])) {
        return linkTo($page, $directory) . $anchor;
    }
    return REPO . '/blob/main/Source/docs/' . implode('/', array_map('rawurlencode', explode('/', $relative))) . $anchor;
}

function renderGuide(string $page, string $locale): string
{
    $file = documentPath($locale . '/' . GUIDES[$page]);
    $environment = new Environment([
        'html_input' => 'strip', 'allow_unsafe_links' => false,
        'heading_permalink' => ['apply_id_to_heading' => true, 'insert' => 'none', 'id_prefix' => '', 'fragment_prefix' => ''],
    ]);
    $environment->addExtension(new CommonMarkCoreExtension());
    $environment->addExtension(new GithubFlavoredMarkdownExtension());
    $environment->addExtension(new HeadingPermalinkExtension());
    $converter = new MarkdownConverter($environment);
    $html = (string) $converter->convert(file_get_contents($file));
    $doc = new DOMDocument();
    $doc->loadHTML('<!doctype html><meta charset="utf-8"><body>' . $html, LIBXML_NONET | LIBXML_NOERROR | LIBXML_NOWARNING);
    foreach (['a' => 'href', 'img' => 'src'] as $tag => $attribute) {
        foreach ($doc->getElementsByTagName($tag) as $element) {
            $element->setAttribute($attribute, guideUrl($element->getAttribute($attribute), $locale));
            if ($tag === 'img') {
                $element->setAttribute('loading', 'lazy');
            }
        }
    }
    $body = $doc->getElementsByTagName('body')->item(0);
    $result = '';
    foreach ($body->childNodes as $child) {
        $result .= $doc->saveHTML($child);
    }
    return $result;
}

function latestScreenshot(string $locale): ?string
{
    $directories = glob(DOCS . '/images/screenshots/*', GLOB_ONLYDIR) ?: [];
    usort($directories, static fn(string $a, string $b): int => version_compare(basename($b), basename($a)));
    foreach ($directories as $directory) {
        $version = basename($directory);
        if (preg_match('/^\d+\.\d+\.\d+$/D', $version)) {
            foreach (array_unique([$locale, 'en']) as $language) {
                $relative = "images/screenshots/$version/$language/main.png";
                if (documentPath($relative)) {
                    return $relative;
                }
            }
        }
    }
    return null;
}
