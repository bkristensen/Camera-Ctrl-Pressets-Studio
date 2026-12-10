# Camera Control Studio website

[Product overview](https://camera-control-studio.briankristensen.dk/?lang=en)

The site uses standalone PHP. It reads the same guides and screenshots as the Windows app from `Source/docs`. Product copy and forms use English and Danish. The stage demo and guides support all 15 published languages. The site reads the browser’s language preferences and falls back to English. A language selected on the page takes priority.

## Run a local preview

Use PHP 8.3 or later with DOM, Mbstring, PDO SQLite, ZIP and OpenSSL. Run from `Source/Website`.

```powershell
composer install
$env:CCS_LOCAL_PREVIEW = '1'
php -S 127.0.0.1:8080 -t public
```

Open [the local preview](http://127.0.0.1:8080/). The forms need a private SQLite database. Email actions need an SMTP service. Use a mail sandbox for tests.

## Deploy

1. Deploy `Source/Website` alongside `Source/docs`. Keep the same folder structure.
2. Run `composer install --no-dev --no-interaction --prefer-dist` in `Source/Website`. Use the committed lock file. Run `composer audit` when you update dependencies.
3. Serve **only** `Source/Website/public` at the site URL. Use HTTPS and redirect HTTP to HTTPS at the web server. If a trusted proxy terminates TLS, configure the web server to pass `HTTPS=on` to PHP on that connection.
4. Configure PHP with `upload_max_filesize=8M`, `post_max_size=9M` and `memory_limit=128M` or higher. Set the web server’s request body limit to 9 MiB. Keep PHP errors out of HTTP responses. Configure access logs to record the path without its query string so that mail links stay private.
5. Set the variables below for PHP and the maintenance commands. Create a private directory for SQLite and restrict it to the service account. If using a proxy, configure trusted client IP handling at the server. PHP uses `REMOTE_ADDR`.
6. Configure ClamAV with a local Unix socket or a listener bound to `127.0.0.1`. Give the PHP account access. Keep definitions current. Set `StreamMaxLength` and `MaxFileSize` above 8 MiB and `MaxScanSize` above 32 MiB for the compressed and expanded data. Confirm scanning works before enabling attachments for visitors. [ClamAV scanning guide](https://docs.clamav.net/manual/Usage/Scanning.html)
7. Test a contact message, a support ZIP, a review and a release signup against your chosen SMTP service. Check the recipient mailbox and the unsubscribe flow.

| Variable | Value |
| --- | --- |
| `CCS_SITE_URL` | Public base URL, such as `https://camera-control-studio.briankristensen.dk/` |
| `CCS_DATABASE` | Absolute SQLite file path in a private directory |
| `CCS_SECRET` | Private random value with at least 32 characters. Generate one with `php -r "echo bin2hex(random_bytes(32)), PHP_EOL;"`. Keep it off the web and out of Git |
| `CCS_SMTP_HOST`, `CCS_SMTP_USER`, `CCS_SMTP_PASSWORD` | Credentials for your SMTP service |
| `CCS_SMTP_PORT` | Port 587 for STARTTLS, or 465 for implicit TLS |
| `CCS_MAIL_FROM` | Verified sender for the SMTP account. Defaults to `kontakt@briankristensen.dk` |
| `CCS_CLAMD_SOCKET` | Absolute path to the ClamAV socket, or a loopback address such as `tcp://127.0.0.1:3310` |

Use an authenticated sender configured with your provider. Contact emails and review alerts go to `kontakt@briankristensen.dk`. Reply to a contact email to answer the visitor.

### Connect the Windows app

Build the app with the final HTTPS URL after you publish the site.

```powershell
dotnet build ../CameraControlStudio/CameraControlStudio.csproj -p:CameraControlStudioSupportPage=https://camera-control-studio.briankristensen.dk/index.php
```

Pass the same property to the publish build or set `CameraControlStudioSupportPage` as a variable in the release build environment. The build exposes **Contact support** under **Settings → Contact & About → Contact**. Save and review a support ZIP first if you want to attach it. The app opens the form with the ZIP selected. You can edit the subject and message and remove the attachment before sending. The build property contains the public URL. Keep SMTP credentials on the server.

### Troubleshoot deployment

- **A ZIP is refused.** Export it using **Save support ZIP** in the app. A support ZIP can contain logs, a screenshot and app settings. The form only accepts the entries the app exports. It checks sizes and names, rebuilds the attachment and asks ClamAV to scan it. Try a new ZIP under 8 MiB. If the form says the check is unavailable, check the ClamAV socket and daemon logs.
- **The form could not send.** Check the SMTP server, credentials and verified sender. Test with your mail sandbox. Logs list the form and error type. Form contents and SMTP passwords stay out of site logs.
- **The desktop link is missing.** Check that the release was built with the final HTTPS URL. The URL must end in `/index.php`. Open the contact form on the website to check the route.

### Reviews and release emails

Run these commands from `Source/Website` with the same environment variables as the site.

| Command | Use |
| --- | --- |
| `php manage.php notify` | Email the owner about new reviews. Run every five minutes from cron or your host’s scheduler |
| `php manage.php reviews` | Read reviews waiting for approval |
| `php manage.php approve 12` | Approve review 12 |
| `php manage.php delete 12` | Remove review 12 |
| `php manage.php prune` | Clear expired rate limits and unconfirmed signups. Run once a day |
| `php manage.php release v1.2.0` | Preview the link and recipient count for that GitHub tag |
| `php manage.php release v1.2.0 --send` | Send to confirmed subscribers |

The home page shows reviews once three are approved. Back up the private database and review access to the backups. Remove rejected reviews and review local copies of support mail when they are no longer needed.

For each release, update the guides and screenshots in `Source/docs` and deploy that directory with the site. The home page picks the newest numbered screenshot folder. The Microsoft Store link stays the same. Once the GitHub release and Store update are live, run the preview command for the exact tag. Check the printed link and start the mailing when ready. Each successful send is recorded before the next recipient. If a run stops, check your SMTP provider for the most recent attempted delivery before retrying.

If you already use WordPress, link to this site from a WordPress menu or host it on a subdomain. Keep the PHP deployment and private data directory under their own document-root configuration.

## Demo image

[The supplied stage image](public/assets/meeting.webp) is saved as WebP. The [JPEG series](public/assets/demo) appears first. The interactive demo then enlarges the whole-stage image and shows the controls. The JPEG series stays visible if the demo cannot start. If you replace the stage image, check the framings in `public/assets/site.css`, regenerate the JPEGs at 480 × 270 pixels and update the alternative text in `demo-copy.php`. The café preset frames the small table and presenter on the right. The detail presets frame the plant and the screen above that area.
