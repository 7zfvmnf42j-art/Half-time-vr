# One Touch Kit Creator

## Required GitHub Actions secrets
- `CLOUDFLARE_API_TOKEN`: permission to deploy Workers.
- `CLOUDFLARE_ACCOUNT_ID`: Cloudflare account ID.
- `DISCORD_KIT_WEBHOOK_URL`: webhook for the One Touch Discord kit-review channel.
- `KIT_ADMIN_TOKEN`: long random private staff review key.

Do not place webhook or review keys in website source or share them in chat.

## Deploy
Add the four secrets in GitHub repository Settings → Secrets and variables → Actions. Run Actions → Deploy One Touch Kit Creator. Copy the Worker URL from the deployment output.

Replace `PASTE_WORKER_URL_HERE` in `kit-creator/index.html` with that URL and commit. The public creator is at:
`https://7zfvmnf42j-art.github.io/Half-time-vr/kit-creator/`

The staff review panel is on the same page and requires the private review key. Approving a kit generates a unique OTK code. Only approved kits can be fetched from `GET /api/kits/{submission-id}` in this initial version. The API returns the generated code and design. The game-side code redemption integration still needs to be added and tested before claiming codes work in the headset.
