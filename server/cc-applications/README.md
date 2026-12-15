# One Touch VR CC Applications

This service sends new official Creator Creator (CC) applications to the configured Discord channel using a private Discord webhook.

## GitHub Actions secrets

In the repository, open Settings → Secrets and variables → Actions and add:

- `CLOUDFLARE_API_TOKEN`: Cloudflare API token with permission to deploy Workers.
- `CLOUDFLARE_ACCOUNT_ID`: Cloudflare account ID.
- `DISCORD_CC_WEBHOOK_URL`: Discord webhook URL for the `#cc-applications` channel in the **One Touch VR** server.

Keep the webhook private. Never put it in the website code or send it in chat.

## Deploy

After adding the secrets, open Actions → **Deploy One Touch CC Applications** → Run workflow. The deployment output gives the Worker URL.

Then edit `cc-apply/index.html` and replace `PASTE_WORKER_URL_HERE` with that Worker URL (for example, `https://one-touch-cc-applications.<your-subdomain>.workers.dev`). Commit the change.

## Application page

Once GitHub Pages has deployed the commit, the form is at:

`https://7zfvmnf42j-art.github.io/Half-time-vr/cc-apply/`

The form sends creator name, Discord username, platform, follower count, profile link, content type, and application reason to the Worker. The Worker forwards the application to Discord. It does not automatically approve applicants or verify their follower counts/Discord identity; staff review remains manual.
