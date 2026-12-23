# Releasing `com.bidinfluence.levelplay` (LevelPlay-SDK-for-Bidinfluence-Unity)

## Release v1.0.0

**Peer:** install **`com.bidinfluence.sdk` `v1.0.0`** first (this package declares **`dependencies` → `com.bidinfluence.sdk`: `1.0.0`**).

**Unity:** minimum **2022.3**.

Bundled native Android core AARs: **`1.0.0`** (`bidinfluence-sdk-lite-no-video` / `bidinfluence-sdk-full-video`) from [bidinfluence-sdk-android v1.0.0](https://github.com/Bidinfluence/bidinfluence-sdk-android/releases/tag/v1.0.0).

1. From repo root:

   ```bash
   python3 -m json.tool package.json
   ./tools/fetch-android-sdk-aars.sh 1.0.0
   ./tools/verify-release-ready.sh
   ```

2. Commit and tag (only when explicitly instructed to publish):

   ```bash
   git add -A
   git status
   git commit -m "Release com.bidinfluence.levelplay 1.0.0"
   git tag v1.0.0
   git push origin main
   git push origin v1.0.0
   ```

3. GitHub Actions builds the UPM ZIP on tag push; create/edit the **GitHub Release** and paste **`CHANGELOG`** section **`[1.0.0]`**.

Current install URL:

```json
"com.bidinfluence.levelplay": "https://github.com/Bidinfluence/LevelPlay-SDK-for-Bidinfluence-Unity.git#v1.0.0"
```
