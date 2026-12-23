# Release checklist — `com.bidinfluence.levelplay` v1.0.0

- [ ] `package.json` version is **`1.0.0`**
- [ ] `dependencies` → **`com.bidinfluence.sdk`** is **`1.0.0`**
- [ ] Bundled Android AARs are **`bidinfluence-sdk-lite-no-video-1.0.0.aar`** and **`bidinfluence-sdk-full-video-1.0.0.aar`**
- [ ] `BidinfluenceLevelPlayBridgeConstants.AdapterVersion` is **`1.0.0`**
- [ ] Android `ADAPTER_VERSION` / `SDK_VERSION` are **`1.0.0`**
- [ ] iOS `kBidinfluenceLP_AdapterVersion` / `kBidinfluenceLP_NetworkSdkVersion` are **`1.0.0`**
- [ ] README / `Documentation~/LEVELPLAY.md` mention **`v1.0.0`** where applicable
- [ ] CHANGELOG has **`## [1.0.0]`**
- [ ] `RELEASE.md` mentions **`v1.0.0`**
- [ ] Run **`./tools/verify-release-ready.sh`** (exit 0)

## Tag and push

```bash
cd LevelPlay-SDK-for-Bidinfluence-Unity
./tools/verify-release-ready.sh
git add -A && git commit -m "Release com.bidinfluence.levelplay 1.0.0"
git tag v1.0.0
git push origin main && git push origin v1.0.0
```

**Order:** tag **`com.bidinfluence.sdk` `v1.0.0`** before this release (hard peer dependency).
