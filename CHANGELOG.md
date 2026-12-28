## [10.1.1](https://github.com/Basis-Theory/dotnet-sdk/compare/v10.1.0...v10.1.1) (2026-12-28)

# [10.1.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v10.0.0...v10.1.0) (2026-12-28)


### Features

* **ENG-15434:** add IP allowlists for Proxies and Applications in .NET SDK ([#162](https://github.com/Basis-Theory/dotnet-sdk/issues/162)) ([070ab50](https://github.com/Basis-Theory/dotnet-sdk/commit/070ab500020f90c70c217bd0d38ab541283a6e4a))

# [10.0.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v9.2.0...v10.0.0) (2026-12-16)


* feat(ENG-15070)!: fix Apple Pay and Google Pay response mismatches ([#160](https://github.com/Basis-Theory/dotnet-sdk/issues/160)) ([25816dc](https://github.com/Basis-Theory/dotnet-sdk/commit/25816dca43b58bcc0eaa2dfd3766c006ff238791))


### BREAKING CHANGES

* the four Apple Pay and Google Pay merchant and certificate DeleteAsync methods now
return WithRawResponseTask<T> with the deleted merchant or certificate instead of
WithRawResponseTask, and ApplePay.Session.CreateAsync now returns object instead of
string.

# [9.2.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v9.1.1...v9.2.0) (2026-12-08)


### Features

* **ENG-15089:** expose decryption_failed on token extras in .NET SDK ([#158](https://github.com/Basis-Theory/dotnet-sdk/issues/158)) ([4a7ff50](https://github.com/Basis-Theory/dotnet-sdk/commit/4a7ff50bb410d84d63f030a58b97981acc354fe3))

## [9.1.1](https://github.com/Basis-Theory/dotnet-sdk/compare/v9.1.0...v9.1.1) (2026-11-19)


### Bug Fixes

* **ENG-13022:** type network token delete conflicts in .NET SDK ([#157](https://github.com/Basis-Theory/dotnet-sdk/issues/157)) ([fe395a2](https://github.com/Basis-Theory/dotnet-sdk/commit/fe395a21407a48d4067e0c53ff929aa2b0e1ecb3))

# [9.1.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v9.0.0...v9.1.0) (2026-11-17)


### Features

* add runtime.execution_role to Reactors and Proxy code transforms ([#156](https://github.com/Basis-Theory/dotnet-sdk/issues/156)) ([1dda33b](https://github.com/Basis-Theory/dotnet-sdk/commit/1dda33b8a5780b3e544e145655a9e66861d8d143))

# [9.0.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v8.5.0...v9.0.0) (2026-11-03)


* feat(ENG-14143)!: return typed objects from applePay.delete and googlePay.delete ([#152](https://github.com/Basis-Theory/dotnet-sdk/issues/152)) ([f3ce888](https://github.com/Basis-Theory/dotnet-sdk/commit/f3ce88876eff94fd287e178c0bb233fa70c7e015))


### BREAKING CHANGES

* applePay.delete and googlePay.delete now return ApplePayDeleteResponse and GooglePayDeleteResponse instead of string.

# [8.5.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v8.4.1...v8.5.0) (2026-10-21)


### Features

* **ENG-13226:** expose network token descriptions in .NET SDK ([#151](https://github.com/Basis-Theory/dotnet-sdk/issues/151)) ([cb74227](https://github.com/Basis-Theory/dotnet-sdk/commit/cb7422748bd729969cdba421cdb2cc5004db9b6b))

## [8.4.1](https://github.com/Basis-Theory/dotnet-sdk/compare/v8.4.0...v8.4.1) (2026-10-16)


### Bug Fixes

* **ENG-13469:** publish to NuGet via trusted publishing ([#150](https://github.com/Basis-Theory/dotnet-sdk/issues/150)) ([df47157](https://github.com/Basis-Theory/dotnet-sdk/commit/df471576c9b97842ac55f898d41f7586f0c96c2b))

# [8.4.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v8.3.0...v8.4.0) (2026-10-16)


### Features

* add Reactor and Proxy runtime log search ([84ae74e](https://github.com/Basis-Theory/dotnet-sdk/commit/84ae74e317fdbb6ee464b2eb55448822c044b010))

# [8.3.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v8.2.0...v8.3.0) (2026-10-01)


### Features

* add Events listing with cursor pagination ([afc8063](https://github.com/Basis-Theory/dotnet-sdk/commit/afc8063e0e35e2c3f44384819427a56fb3dcf0fb))

# [8.2.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v8.1.0...v8.2.0) (2026-09-16)


### Features

* add proxy hostname transfer, runtime log options, and account updater merchant header ([da2ec4b](https://github.com/Basis-Theory/dotnet-sdk/commit/da2ec4b50747f08d91da558f61be2161ce6a770e))

# [8.1.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v8.0.0...v8.1.0) (2026-09-11)


### Features

* **ENG-11715:** resolve US and EU environments to regional hosts ([#145](https://github.com/Basis-Theory/dotnet-sdk/issues/145)) ([c4cc68c](https://github.com/Basis-Theory/dotnet-sdk/commit/c4cc68cd9079fc22df16fc7494aaf24ecdad9077))

# [8.0.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v7.0.1...v8.0.0) (2026-07-15)


### Features

* add async Reactor SDK contract ([b2077e6](https://github.com/Basis-Theory/dotnet-sdk/commit/b2077e6a4b3acede4fb44f3b7128b752c95b0963))


### BREAKING CHANGES

* Reactor request and response models now use ReactorRuntime instead of Runtime for runtime configuration.

## [7.0.1](https://github.com/Basis-Theory/dotnet-sdk/compare/v7.0.0...v7.0.1) (2026-06-30)


### Bug Fixes

* preserve request body across .NET SDK retries ([#139](https://github.com/Basis-Theory/dotnet-sdk/issues/139)) ([2fc9937](https://github.com/Basis-Theory/dotnet-sdk/commit/2fc993766502d147b53e05784e6eae7b503658cb))

# [7.0.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v6.10.0...v7.0.0) (2026-06-05)


* feat!: Major updates ([#136](https://github.com/Basis-Theory/dotnet-sdk/issues/136)) ([a3dbf5b](https://github.com/Basis-Theory/dotnet-sdk/commit/a3dbf5befcd93180b87384fae8728925b87ce027))


### BREAKING CHANGES

* See below

#### Method return types: `Task<T>` → `WithRawResponseTask<T>`

All async methods now return `WithRawResponseTask<T>` instead of `Task<T>`. Fern includes compatibility shims so that `await client.Tokens.GetAsync(id)` continues to compile and behave identically. However, patterns that reference the return type explicitly will break:

- **`Task.WhenAll(...)` and similar combinators** — `var t = client.Tokens.GetAsync(id)` now infers `WithRawResponseTask<Token>`, which is not directly accepted where `Task<Token>` is expected. Wrap with an explicit `await` or cast.
- **Binary compatibility** — assemblies compiled against 6.x will throw `MissingMethodException` at runtime against this version.

Methods that return non-generic `Task` (e.g. `DeleteAsync`) are unaffected.

#### `AdditionalProperties` is now read-only

The `AdditionalProperties` property on model types changed from `IDictionary<string, JsonElement>` to `ReadOnlyAdditionalProperties`, which implements `IReadOnlyDictionary`. Read operations (`ContainsKey`, `TryGetValue`, indexer get, `foreach`) continue to work. Mutation calls (`.Add`, `.Remove`, `["key"] = value`) will no longer compile.

#### `ApplicationKeys.ListAsync` — key filter parameter renamed

The query parameter for filtering by key ID was renamed from `Id` to `KeyId` to resolve a naming collision with the `Id` path parameter. Update any `ApplicationKeysListRequest` instances that set `Id` to use `KeyId` instead.

#### `Tenants.Connections.DeleteAsync` — no longer returns a response body

`DeleteAsync` now returns `Task` (void). Remove any code that reads a return value from this call.

#### `Tenants.Members.ListAsync` — now returns a pager

The method now returns `Pager<TenantMemberResponse>` instead of a flat response object. Update iteration code to consume the pager rather than accessing a `.Data` array directly.

#### `Enrichments.CardDetailsAsync` — method renamed

The method name is now explicitly `CardDetailsAsync`. If you were calling the previously auto-derived name, update your call sites to `CardDetailsAsync`.

#### `Tenants.Owner.TransferAsync` — method renamed

The method name is now explicitly `TransferAsync`. If you were calling the previously auto-derived name, update your call sites to `TransferAsync`.

# [6.10.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v6.9.0...v6.10.0) (2026-06-01)


### Features

* Add network token account endpoint ([ab235b6](https://github.com/Basis-Theory/dotnet-sdk/commit/ab235b647cd6dc4e381fbe0093c9150f60473217))

# [6.9.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v6.8.0...v6.9.0) (2026-05-20)


### Features

* update Vault API spec ([443554f](https://github.com/Basis-Theory/dotnet-sdk/commit/443554fd047c0eaf310316061fbe79c0579e9384))

# [6.8.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v6.7.0...v6.8.0) (2026-05-15)


### Features

* **SDK:** remove additionalProperties on AgenticCard ([7125561](https://github.com/Basis-Theory/dotnet-sdk/commit/7125561d79f230fce0ea9eb06efe516e863bf524))

# [6.7.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v6.6.0...v6.7.0) (2026-05-15)


### Features

* **SDK:** update accountUpdatedJob request ([3bf0de0](https://github.com/Basis-Theory/dotnet-sdk/commit/3bf0de02de68a7b39290467133a2194d6dafe3b4))

# [6.6.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v6.5.0...v6.6.0) (2026-05-06)


### Features

* **SDK:** update accountUpdatedJob Schema ([#123](https://github.com/Basis-Theory/dotnet-sdk/issues/123)) ([ea15ef1](https://github.com/Basis-Theory/dotnet-sdk/commit/ea15ef153a628191426b26d0dec213c70e4151f6))

# [6.5.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v6.4.0...v6.5.0) (2026-04-08)


### Features

* Add Agentic ([#119](https://github.com/Basis-Theory/dotnet-sdk/issues/119)) ([fe1d18d](https://github.com/Basis-Theory/dotnet-sdk/commit/fe1d18d940b4676a171437f7983559787b4ef37d))

# [6.4.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v6.3.0...v6.4.0) (2026-03-31)


### Features

* Add metatdata to 3DS authenticate session ([2772d44](https://github.com/Basis-Theory/dotnet-sdk/commit/2772d4412bb51799ad9bb7f5d710165eb5877eb0))

# [6.3.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v6.2.0...v6.3.0) (2026-02-24)


### Features

* Updating API contracts ([#112](https://github.com/Basis-Theory/dotnet-sdk/issues/112)) ([d9fb1a7](https://github.com/Basis-Theory/dotnet-sdk/commit/d9fb1a76314e2e8c5a4207ef4697b02acc814c37))

# [6.2.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v6.1.0...v6.2.0) (2026-02-04)


### Features

* Adding 3DS metadata attribute + merchant id ([466ca02](https://github.com/Basis-Theory/dotnet-sdk/commit/466ca02bdf5a9c297d6887107ee5e3a87ee76f2c))

# [6.1.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v6.0.0...v6.1.0) (2026-01-27)


### Features

* add disable_detokenization to proxy configuration  ([64d293b](https://github.com/Basis-Theory/dotnet-sdk/commit/64d293bc9e02b9ef7c32a7f27496c393e05eef3c))

# [6.0.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v5.2.0...v6.0.0) (2026-01-22)


### Features

* Updating Reactor Request objects ([6d15b6c](https://github.com/Basis-Theory/dotnet-sdk/commit/6d15b6c8b8a26ce38a57d39e9e25e337ddeadc41))


### BREAKING CHANGES

* This version removes the existing Reactors Request objects for Reactors and Reactors Async, allowing the use of dynamic objects

# [5.2.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v5.1.0...v5.2.0) (2025-12-09)


### Features

* Change Reactor Runtime to object ([f8f64ef](https://github.com/Basis-Theory/dotnet-sdk/commit/f8f64efe9f2ea3ec987e9f945de1991349211a86))

# [5.1.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v5.0.0...v5.1.0) (2025-12-02)


### Features

* supporting new environments ([23917f1](https://github.com/Basis-Theory/dotnet-sdk/commit/23917f15c3ae8bf4964c203428fce2a2d5847a17))

# [5.0.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v4.1.0...v5.0.0) (2025-10-30)


### Features

* renaming keys endpoint properties, and removing get tokens v1  ([#93](https://github.com/Basis-Theory/dotnet-sdk/issues/93)) ([e40bc87](https://github.com/Basis-Theory/dotnet-sdk/commit/e40bc870ec1a54d8942775512a486217fc7bcf47))


### BREAKING CHANGES

* The get tokens v1 endpoint was removed, and the properties of the keys endpoint were renamed

# [4.1.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v4.0.0...v4.1.0) (2025-08-22)


### Features

* Add DELETE endpoint for ApplePay ([303c605](https://github.com/Basis-Theory/dotnet-sdk/commit/303c6052d46ae4d66d3fd780548c4b9c9b947c66))

# [4.0.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v3.3.0...v4.0.0) (2025-08-14)


### Features

* Add Google Pay endpoints ([fa37c69](https://github.com/Basis-Theory/dotnet-sdk/commit/fa37c6994339839029ba2ffb37ad69e4955532fe))


### BREAKING CHANGES

* Updated Token Usage response and removes expires_at from Applications

# [3.3.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v3.2.0...v3.3.0) (2025-08-11)


### Features

* Better support for downloading document data ([#85](https://github.com/Basis-Theory/dotnet-sdk/issues/85)) ([cfbaa44](https://github.com/Basis-Theory/dotnet-sdk/commit/cfbaa44bbbeff05b6cd456200fb24ce7ff1ec71e))

# [3.2.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v3.1.0...v3.2.0) (2025-07-22)


### Features

* Add documents ([#77](https://github.com/Basis-Theory/dotnet-sdk/issues/77)) ([a24e7f8](https://github.com/Basis-Theory/dotnet-sdk/commit/a24e7f81ff601a83ef9f7550b5f75a85ad26f2ca))

# [3.1.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v3.0.0...v3.1.0) (2025-06-04)


### Features

* Add Apple Pay unlink support ([6de68ab](https://github.com/Basis-Theory/dotnet-sdk/commit/6de68ab2750e080c10edc151bc0ac008f5910db3))

# [3.0.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v2.6.0...v3.0.0) (2025-05-20)


### Features

* Add Apple Pay Token support ([2e5fe6a](https://github.com/Basis-Theory/dotnet-sdk/commit/2e5fe6ae8acb89219f5a018f12f01e8c3bf61f99))


### BREAKING CHANGES

* The old methods for using Apple Pay and Token Intents have moved to the "connection" namespace.

# [2.6.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v2.5.0...v2.6.0) (2025-05-07)


### Features

* add network tokens and 3ds co-badged cards props ([f9e951b](https://github.com/Basis-Theory/dotnet-sdk/commit/f9e951beea3ed2a3ce6b37f0d136a3c5097a9ec2))

# [2.5.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v2.4.0...v2.5.0) (2025-05-05)


### Features

* adds account updater endpoints ([#59](https://github.com/Basis-Theory/dotnet-sdk/issues/59)) ([a47c82a](https://github.com/Basis-Theory/dotnet-sdk/commit/a47c82a22891d0a2d8d521ab584ad9b5e267a35c))

# [2.4.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v2.3.0...v2.4.0) (2025-04-29)


### Features

* update version of GH action ([#57](https://github.com/Basis-Theory/dotnet-sdk/issues/57)) ([50e6ff5](https://github.com/Basis-Theory/dotnet-sdk/commit/50e6ff530fe6b1b0c26925f1ea167cf20c41d870))

# [2.3.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v2.2.0...v2.3.0) (2025-04-01)


### Features

* Add registerAll to Apple Pay Domains and network token create ([4d98ee4](https://github.com/Basis-Theory/dotnet-sdk/commit/4d98ee4ea52d494bca63753698f37d67e040e0f4))

# [2.2.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v2.1.0...v2.2.0) (2025-03-28)


### Features

* trigger release for previous threeds updates ([#51](https://github.com/Basis-Theory/dotnet-sdk/issues/51)) ([b513bd2](https://github.com/Basis-Theory/dotnet-sdk/commit/b513bd22d912463b03786b57e6bf7f7f14d77fd9))

# [2.1.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v2.0.0...v2.1.0) (2025-03-28)


### Features

* update threeds authentication props ([70e756c](https://github.com/Basis-Theory/dotnet-sdk/commit/70e756c8e16ad641b59cac84103026a3adc167a5))

# [2.0.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v1.1.0...v2.0.0) (2025-03-19)


### Features

* Reworked Client ([2cebcbe](https://github.com/Basis-Theory/dotnet-sdk/commit/2cebcbef4cdef93d8bb6551190f59677b70aed8a))


### BREAKING CHANGES

* Endpoints that use the `Pager` are now required to be `await`ed.

Example:
`var tokens = client.Tokens.ListV2Async(...)`

becomes

`var tokens = await client.Tokens.ListV2Async(...);`

# [1.1.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v1.0.1...v1.1.0) (2025-03-18)


### Features

* Apple Pay support ([009abc0](https://github.com/Basis-Theory/dotnet-sdk/commit/009abc01e426e4c64f66fd357acf122777f910d8))

## [1.0.1](https://github.com/Basis-Theory/dotnet-sdk/compare/v1.0.0...v1.0.1) (2025-03-18)


### Bug Fixes

* Fix tests ([#41](https://github.com/Basis-Theory/dotnet-sdk/issues/41)) ([5f795f0](https://github.com/Basis-Theory/dotnet-sdk/commit/5f795f08fe0a650edb90342303d369d18a3a6ad5))

# [1.0.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v0.3.1...v1.0.0) (2025-03-05)


### Features

* adding get token intents ([ecd328c](https://github.com/Basis-Theory/dotnet-sdk/commit/ecd328cc4c7889ee8328fd3f92228e79e605c545))


### BREAKING CHANGES

* Updated Token Usage response and removes expires_at from Applications

## [0.3.1](https://github.com/Basis-Theory/dotnet-sdk/compare/v0.3.0...v0.3.1) (2025-01-31)


### Bug Fixes

* Add `network_token` to token intents ([ae1fe7a](https://github.com/Basis-Theory/dotnet-sdk/commit/ae1fe7acb8f1e40ae53d3a53203458b469b443c7))

# [0.3.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v0.2.0...v0.3.0) (2025-01-30)


### Features

* Add Google Pay Tokenization ([a824fe5](https://github.com/Basis-Theory/dotnet-sdk/commit/a824fe556df9fb541286cdcf6a1b014fc39260f6))

# [0.2.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v0.1.5...v0.2.0) (2025-01-27)


### Features

* Google Pay ([1192781](https://github.com/Basis-Theory/dotnet-sdk/commit/11927817cfc6c073c64db19e6baaeec6e704872e))

## [0.1.5](https://github.com/Basis-Theory/dotnet-sdk/compare/v0.1.4...v0.1.5) (2024-11-20)


### Bug Fixes

* Add token-intents ([#28](https://github.com/Basis-Theory/dotnet-sdk/issues/28)) ([7c17942](https://github.com/Basis-Theory/dotnet-sdk/commit/7c17942da3d1d9c902de8f1ee45b6493fd777f65))

## [0.1.4](https://github.com/Basis-Theory/dotnet-sdk/compare/v0.1.3...v0.1.4) (2024-11-20)


### Bug Fixes

* Update to latest specs ([#27](https://github.com/Basis-Theory/dotnet-sdk/issues/27)) ([81cc857](https://github.com/Basis-Theory/dotnet-sdk/commit/81cc857db3d36d2d5f6ab0617b3112a1a1e47d3f))

## [0.1.3](https://github.com/Basis-Theory/dotnet-sdk/compare/v0.1.2...v0.1.3) (2024-11-20)


### Bug Fixes

* Support auto-pagination ([#23](https://github.com/Basis-Theory/dotnet-sdk/issues/23)) ([c78071f](https://github.com/Basis-Theory/dotnet-sdk/commit/c78071fe60c4bae731613eb5ba81451f2a341623))

## [0.1.2](https://github.com/Basis-Theory/dotnet-sdk/compare/v0.1.1...v0.1.2) (2024-11-19)


### Bug Fixes

* permissions.list method ([#22](https://github.com/Basis-Theory/dotnet-sdk/issues/22)) ([3f48fda](https://github.com/Basis-Theory/dotnet-sdk/commit/3f48fda2a18a56376669c162ad0307e2611e4206))

## [0.1.1](https://github.com/Basis-Theory/dotnet-sdk/compare/v0.1.0...v0.1.1) (2024-11-19)


### Bug Fixes

* Upgrade to latest specs ([#21](https://github.com/Basis-Theory/dotnet-sdk/issues/21)) ([5591ef1](https://github.com/Basis-Theory/dotnet-sdk/commit/5591ef1a68f814a8f7a5f9399c1af5e5e1b40381))

# [0.1.0](https://github.com/Basis-Theory/dotnet-sdk/compare/v0.0.4...v0.1.0) (2024-11-18)


### Features

* Add support for Idenpotency Key and PATCH methods ([#18](https://github.com/Basis-Theory/dotnet-sdk/issues/18)) ([873287e](https://github.com/Basis-Theory/dotnet-sdk/commit/873287e30ece92bed440a1061510289fd60993da))

## [0.0.4](https://github.com/Basis-Theory/dotnet-sdk/compare/v0.0.3...v0.0.4) (2024-11-05)


### Bug Fixes

* Reorganizes 3DS, Tenant Owner, and Enrichments ([#12](https://github.com/Basis-Theory/dotnet-sdk/issues/12)) ([a0f6e5f](https://github.com/Basis-Theory/dotnet-sdk/commit/a0f6e5f83a9098137139059b9ac36f58dac53af4))
