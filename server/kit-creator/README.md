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

The staff review panel is on the same page and requires the private review key. Approving a kit generates a unique OTK code. Only approved kits can be fetched from `GET /api/kits/{submission-id}` in this initial version. The API returns the generated code and design. Approved kits can also be fetched by code at `GET /api/codes/{OTK-CODE}`. The Unity locker now has a code redemption field and saves the approved kit colours to the player profile; the match setup applies those shirt, shorts, and sock colours to the player's team. The Unity changes have not yet been compiled or tested in a Quest build.


## Game-side setup
After deploying the Worker, replace `PASTE_KIT_WORKER_URL_HERE` in `UnityProject/Assets/Scripts/LockerStore.cs` with the deployed Worker URL, then rebuild the Quest APK. The website's `PASTE_WORKER_URL_HERE` must use the same URL. Rebuild is required before kit-code redemption appears in an installed copy of the game.
