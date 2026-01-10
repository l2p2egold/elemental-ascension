# Changelog

## [0.3.0](https://github.com/l2p2egold/elemental-ascension/compare/elemental-ascension-v0.2.0...elemental-ascension-v0.3.0) (2026-01-10)


### Features

* **foundation:** day0011 character API + Unity wrapper ([#10](https://github.com/l2p2egold/elemental-ascension/issues/10)) ([a32fd3d](https://github.com/l2p2egold/elemental-ascension/commit/a32fd3d6903f1651a52c775c182f8a337f9790ea))
* **server:** add /health readiness (optional pg/redis) + dev compose ([#38](https://github.com/l2p2egold/elemental-ascension/issues/38)) ([30b541c](https://github.com/l2p2egold/elemental-ascension/commit/30b541c15d9c966b6268b4406d097dc450dff9b4))
* **server:** delete character endpoint ([#14](https://github.com/l2p2egold/elemental-ascension/issues/14)) ([29b9723](https://github.com/l2p2egold/elemental-ascension/commit/29b9723aaa0c04792b5680dbcac0afaa5df8a860))
* **server:** dev ports + start:dev ([#39](https://github.com/l2p2egold/elemental-ascension/issues/39)) ([763ea56](https://github.com/l2p2egold/elemental-ascension/commit/763ea5676bd55c250ff1f27c0ea21d1d2cb7dedf))
* **ui:** day0013 character select api flow ([#12](https://github.com/l2p2egold/elemental-ascension/issues/12)) ([41dce43](https://github.com/l2p2egold/elemental-ascension/commit/41dce43dbbe6729e8d879692be013ec7c4af5690))


### Bug Fixes

* **ci:** clear stale Unity lockfile before runs ([#21](https://github.com/l2p2egold/elemental-ascension/issues/21)) ([cf43f2e](https://github.com/l2p2egold/elemental-ascension/commit/cf43f2e8836810ed907f912e1f7bfd6e46fae9dd))
* **ci:** disable setup-node npm cache on self-hosted ([#20](https://github.com/l2p2egold/elemental-ascension/issues/20)) ([0b3f299](https://github.com/l2p2egold/elemental-ascension/commit/0b3f299138a79c1a30059086a584bfb8bc0bea0c))
* **ci:** harden checks (install server deps, optional scripts) ([#25](https://github.com/l2p2egold/elemental-ascension/issues/25)) ([544666d](https://github.com/l2p2egold/elemental-ascension/commit/544666d30b0f16692135b8e002a507788df6e48c))
* **ci:** make lint step optional in checks ([#22](https://github.com/l2p2egold/elemental-ascension/issues/22)) ([48539ae](https://github.com/l2p2egold/elemental-ascension/commit/48539ae69c20d4626a4358bdcec9d629b7f44165))
* **ci:** make server test step optional in checks ([#24](https://github.com/l2p2egold/elemental-ascension/issues/24)) ([47d9741](https://github.com/l2p2egold/elemental-ascension/commit/47d97419ffe705f680ae549d8d156082c4a3cd4a))
* **ci:** use npm run lint --if-present in checks ([#23](https://github.com/l2p2egold/elemental-ascension/issues/23)) ([c3853ed](https://github.com/l2p2egold/elemental-ascension/commit/c3853ed559e553b76ec3a2d5fbd6b09f304dcfbb))
* **client:** set Active Input Handling to Both for playmode tests ([#19](https://github.com/l2p2egold/elemental-ascension/issues/19)) ([74bd8ae](https://github.com/l2p2egold/elemental-ascension/commit/74bd8ae22ab73ca82bd8d96b1403dacdb06f5353))
* **server:** make tsc build pass ([#11](https://github.com/l2p2egold/elemental-ascension/issues/11)) ([627ce75](https://github.com/l2p2egold/elemental-ascension/commit/627ce75781f806c0d46701e832957753f18c9326))


### Chores

* add merge_safe helper ([#27](https://github.com/l2p2egold/elemental-ascension/issues/27)) ([645be53](https://github.com/l2p2egold/elemental-ascension/commit/645be53d786193db55892b9f3865e5749383bbfc))
* add PR template, security policy, CI concurrency ([#32](https://github.com/l2p2egold/elemental-ascension/issues/32)) ([55e01cb](https://github.com/l2p2egold/elemental-ascension/commit/55e01cbcde3c9561dc6b0d35633b0cfd6f5239ac))
* **ci:** add required checks contract helper ([#28](https://github.com/l2p2egold/elemental-ascension/issues/28)) ([94ee811](https://github.com/l2p2egold/elemental-ascension/commit/94ee8116fce812537685ab2bea2a9a5bbf7c37ab))
* **ci:** add self-hosted macOS e2e workflow ([#16](https://github.com/l2p2egold/elemental-ascension/issues/16)) ([2a88f3d](https://github.com/l2p2egold/elemental-ascension/commit/2a88f3d16682823fd82c64fea5df4cefa185357a))
* **ci:** fix e2e workflow yaml ([#17](https://github.com/l2p2egold/elemental-ascension/issues/17)) ([a0019c0](https://github.com/l2p2egold/elemental-ascension/commit/a0019c00ce027b4d3e4bd5b1acf4b4822c82387a))
* **ci:** harden e2e runner env ([#18](https://github.com/l2p2egold/elemental-ascension/issues/18)) ([5162b77](https://github.com/l2p2egold/elemental-ascension/commit/5162b77c89712f6c9cb51f10f5c5a06b1fda4ed5))
* **ci:** include component in release-please PR title ([#8](https://github.com/l2p2egold/elemental-ascension/issues/8)) ([ca2cf1a](https://github.com/l2p2egold/elemental-ascension/commit/ca2cf1a987ee6d8d1cb772e686cb30a2dd27dc9f))
* **ci:** pin check-run job names ([#30](https://github.com/l2p2egold/elemental-ascension/issues/30)) ([043b41c](https://github.com/l2p2egold/elemental-ascension/commit/043b41c3dc5b973ea471953cfa67f73255a8c3cd))
* **ci:** wait for check-runs in ci_required_checks ([#34](https://github.com/l2p2egold/elemental-ascension/issues/34)) ([bd69089](https://github.com/l2p2egold/elemental-ascension/commit/bd69089bd6afa59abd5fe8415ca089c65b49a65d))
* **ci:** wait for green required checks ([#36](https://github.com/l2p2egold/elemental-ascension/issues/36)) ([a94bfa4](https://github.com/l2p2egold/elemental-ascension/commit/a94bfa430b0e9d02d614f585573d53ecf76d944b))
* harden merge_safe helper ([#29](https://github.com/l2p2egold/elemental-ascension/issues/29)) ([cf1a4d9](https://github.com/l2p2egold/elemental-ascension/commit/cf1a4d931f29a93c6f4c3555682ef35bade18628))


### Tests

* **client:** day0014 character api e2e ([#13](https://github.com/l2p2egold/elemental-ascension/issues/13)) ([5e40717](https://github.com/l2p2egold/elemental-ascension/commit/5e40717b5ebbb8be0274a98b46420375ed554585))
* **client:** fix e2e generic inference ([#15](https://github.com/l2p2egold/elemental-ascension/issues/15)) ([ffe31aa](https://github.com/l2p2egold/elemental-ascension/commit/ffe31aaedfbb8eaefaf9b7c95e4304ab4275d6a8))

## [0.2.0](https://github.com/l2p2egold/elemental-ascension/compare/elemental-ascension-v0.1.0...elemental-ascension-v0.2.0) (2026-01-09)

### Features

- **day0004:** runtime root + bootstrap auto-flow + scene flow PlayMode test ([3222bab](https://github.com/l2p2egold/elemental-ascension/commit/3222bab58d9919c9147af20089c760f127d6aeb1))
- **day0005:** scene router + scene constants + router PlayMode smoke test ([ae5e4be](https://github.com/l2p2egold/elemental-ascension/commit/ae5e4bedfe48d9663e0dac5b0465f80dee99b432))
- **docs:** add release process documentation ([88a1124](https://github.com/l2p2egold/elemental-ascension/commit/88a1124ce68b3b3227dc8c0a3df12303eab42505))
- **docs:** add release process documentation ([4ca81fb](https://github.com/l2p2egold/elemental-ascension/commit/4ca81fbafec55ffcc4481270b72a522d69cf3cc5))
- login health gate + auto-scaffold UI + continue to CharacterSelect ([d67e80d](https://github.com/l2p2egold/elemental-ascension/commit/d67e80dd9407c71b83947054c0f91c2d12f7f3e8))
- runtime client config + login /health probe + batch ensurers ([35dc835](https://github.com/l2p2egold/elemental-ascension/commit/35dc8355f385f81a5183646747e44dcf16aac0b6))
- scaffold CharacterSelect + HavenHub UI and navigation ([5baea2e](https://github.com/l2p2egold/elemental-ascension/commit/5baea2eee741ad300dea1f938493fd93d0ecf254))
- **server:** add hook validation ([684988b](https://github.com/l2p2egold/elemental-ascension/commit/684988b6ab748e537445d3caa94d6ef277d31674))

### Bug Fixes

- add EAHttp.CreateGet shim for LoginHealthProbe ([9ce4606](https://github.com/l2p2egold/elemental-ascension/commit/9ce4606388f57b9f84d276dfcb196e670bfc97e6))
- align LoginHealthProbe usings with actual EAConfig/EAHttp namespaces ([a39a620](https://github.com/l2p2egold/elemental-ascension/commit/a39a620cf1458a4830ec16bf8cd8e25a5603a0c8))
- allow EA_HEALTH_URL override and fallback for LoginHealthProbe ([5c274fc](https://github.com/l2p2egold/elemental-ascension/commit/5c274fc895052bdd274a9d8d896c5a80579a7967))
- correct EAEnsureScenesInBuild Debug.Log overload ([b1f56b2](https://github.com/l2p2egold/elemental-ascension/commit/b1f56b2a238701d31b2df3c188845217542099a0))
- **day0002:** make ci_verify compatible with macOS bash 3.2 ([5226b49](https://github.com/l2p2egold/elemental-ascension/commit/5226b49bf7a516b4e3d5136e5e1a65b212858ba3))
- **day0003:** compile PlayMode tests via asmdef + guard test code ([c333f92](https://github.com/l2p2egold/elemental-ascension/commit/c333f9219cf4128ab775dfc842b143dccd21246f))
- **day0003:** make PlayMode smoke test independent of EA runtime namespaces ([486536d](https://github.com/l2p2egold/elemental-ascension/commit/486536de0bbb8110e9f05ea7025820bb0270ad51))
- **day0003:** make PlayMode smoke test independent of EA runtime namespaces ([e95c5ec](https://github.com/l2p2egold/elemental-ascension/commit/e95c5ec9cdced7472c6e5323cfc33a80cb982450))
- **day0004:** update bootstrap smoke test to tolerate auto-flow ([c4578ba](https://github.com/l2p2egold/elemental-ascension/commit/c4578ba5fef43e25675577e8396db1fd1383924c))
- **day0005:** add EA.Scenes asmdef and reference it from PlayMode tests ([ad8918d](https://github.com/l2p2egold/elemental-ascension/commit/ad8918d3b35eae9f817a32aca305ef4dde56332b))
- **day0005:** expose EA.Scenes to PlayMode tests (namespaces + asmdef refs) ([8b2a872](https://github.com/l2p2egold/elemental-ascension/commit/8b2a872fd5dbdafcd4b8f5422b85cfa3680ee11b))
- **day0005:** namespace scenes router + make router smoke test compile ([93f9c6e](https://github.com/l2p2egold/elemental-ascension/commit/93f9c6e16ee66a75b13b4c01d80d49a4fa8a17d7))
- make LoginHealthProbe debug dump field-name agnostic ([671f85c](https://github.com/l2p2egold/elemental-ascension/commit/671f85c8ed8d2272afaf04fd391f239788eefe1c))
- remove DontDestroyOnLoad from editor login scene wiring ([e219ad3](https://github.com/l2p2egold/elemental-ascension/commit/e219ad381124b282b3c07129ec4e926b6109f08c))
- Unity 6 built-in font uses LegacyRuntime.ttf (not Arial.ttf) ([7d86959](https://github.com/l2p2egold/elemental-ascension/commit/7d869590f289515a20262a16ad7628af4358aedd))
- Unity-safe playmode state handling in probe dump runner ([c9d9314](https://github.com/l2p2egold/elemental-ascension/commit/c9d9314e4b1661379dc0fda047a8a32d7d3c7255))

### Documentation

- update repo readme and Unity scene template settings ([6c4ea18](https://github.com/l2p2egold/elemental-ascension/commit/6c4ea185715c9916cb671fd3ddc4fe1a1848f896))

### Chores

- add EAEnsureScenesInBuild runner for batchmode executeMethod ([3bf213b](https://github.com/l2p2egold/elemental-ascension/commit/3bf213b73265d9bae838a0e13eb711ac1f6ce279))
- add headless LoginHealthProbe dump runner ([2670a29](https://github.com/l2p2egold/elemental-ascension/commit/2670a29119521ba0c1c088b1ee5f00aef96b7aed))
- add headless playmode runner for login probe dump ([3699dae](https://github.com/l2p2egold/elemental-ascension/commit/3699daebee467e846e2f78719f67a9f7b50a1549))
- add infra scaffold ([5a99e84](https://github.com/l2p2egold/elemental-ascension/commit/5a99e84d308bc201e5c532863a83db041d93de42))
- add tools/run_all.sh (compile + tests + log scan) ([ab778f0](https://github.com/l2p2egold/elemental-ascension/commit/ab778f06cef5a9c512201728e8dee196601b4817))
- add Unity meta files for probe runners ([08d2609](https://github.com/l2p2egold/elemental-ascension/commit/08d2609b13b41564677b9c2921eb937a12abf9a3))
- add verify shortcut ([5e8ac1e](https://github.com/l2p2egold/elemental-ascension/commit/5e8ac1e108a4cb29c24192eb0831ecb9e27dbb2a))
- **ci:** add CODEOWNERS and enable manual CI runs ([66261bf](https://github.com/l2p2egold/elemental-ascension/commit/66261bf1ff1ff0e6c7c03f96ffbab96e1cb9d5f0))
- **ci:** add github actions checks and PR discipline ([3aebccf](https://github.com/l2p2egold/elemental-ascension/commit/3aebccf104e3c8af612eee4cc3536eab83260305))
- **ci:** add release-please automation ([8579378](https://github.com/l2p2egold/elemental-ascension/commit/85793787a6e01688c13de02fd23c921073ec9ae6))
- **ci:** configure release-please manifest mode ([bd8255c](https://github.com/l2p2egold/elemental-ascension/commit/bd8255cf9c26b9586a93a3497ec1af394b1352c0))
- **ci:** configure release-please manifest mode ([b931c5f](https://github.com/l2p2egold/elemental-ascension/commit/b931c5fb616e0de5fca0188d5a7b1a54bc6b97ff))
- **ci:** fix release-please manifest package mapping ([ddf538c](https://github.com/l2p2egold/elemental-ascension/commit/ddf538c5fe45c2a3bd908a2b5792037ffa9e4c97))
- **ci:** fix release-please manifest package mapping ([4354eb5](https://github.com/l2p2egold/elemental-ascension/commit/4354eb55392ab9ab2d097a19e074b74fcd8fe3c3))
- **day0001:** bootstrap repo structure ([1e525ec](https://github.com/l2p2egold/elemental-ascension/commit/1e525ec2e128f43a0d0b69d68f97d631e6df3512))
- **day0001:** generate base scenes + build settings + bootstrapper ([6dea230](https://github.com/l2p2egold/elemental-ascension/commit/6dea2304a67c74949c305c67dc186c45a6c1a02c))
- **day0002:** add CI-safe verify + local headless Unity compile ([245892c](https://github.com/l2p2egold/elemental-ascension/commit/245892ce1ceedc25747c822fd0ba48affcefdced))
- **day0003:** add PlayMode smoke tests + terminal test runner ([a9a598e](https://github.com/l2p2egold/elemental-ascension/commit/a9a598e87e6580ea83d98efa01d4090eaf320e49))
- **day0004:** add runtime spine setup script ([989f6fa](https://github.com/l2p2egold/elemental-ascension/commit/989f6fa32843813a11c69b61a2df573c2b1600a9))
- **day0005:** add scene router setup script ([1b06ca7](https://github.com/l2p2egold/elemental-ascension/commit/1b06ca73a341f207d0ade891baf90d397be6dee8))
- **day0005:** commit Scenes folder meta after asmdef split ([e84fe64](https://github.com/l2p2egold/elemental-ascension/commit/e84fe644a0e897be62c55a33b99cc926aba3e132))
- **docs:** add GitHub issue templates ([9c672dd](https://github.com/l2p2egold/elemental-ascension/commit/9c672dd6e1d7dee907f01bca9dea88c5e4765deb))
- ensure client config asset + login wiring in batch runner ([05f6d41](https://github.com/l2p2egold/elemental-ascension/commit/05f6d413f8e5c5037737cc3c360ae3bdc7d9517d))
- ignore local tool logs ([0db36e3](https://github.com/l2p2egold/elemental-ascension/commit/0db36e3062f8c7e44a3aee217bba24dba6d96050))
- ignore macOS .DS_Store ([d93ad45](https://github.com/l2p2egold/elemental-ascension/commit/d93ad456cd083c0b67168751e23cacc613b500aa))
- ignore macOS + local setup logs ([0111209](https://github.com/l2p2egold/elemental-ascension/commit/0111209c4de5442a7faee1c4ccdd15ab17a51124))
- log LoginHealthProbe url/timeout on probe start ([62c0695](https://github.com/l2p2egold/elemental-ascension/commit/62c06955977fd90e832d8b3ac0ff3d59344a1695))
- make verify fail on dirty tree ([24caaf9](https://github.com/l2p2egold/elemental-ascension/commit/24caaf9b3aaf67f6f4fb43568dc7a6b610bd230b))
- persist auto-scaffolded Login UI + scene wiring ([3458805](https://github.com/l2p2egold/elemental-ascension/commit/3458805a8e3b1c9a166a4f6196c039777167f204))
- persist CharacterSelect/HavenHub auto-wiring + Unity meta files ([3983057](https://github.com/l2p2egold/elemental-ascension/commit/3983057f8e143eb39cb310460ed7cc32d3196bed))
- run EAEnsureScenesInBuildRunner during batch compile ([4722982](https://github.com/l2p2egold/elemental-ascension/commit/47229824603c94532d81f896f0c823898e9f3fa7))
- **tools:** add commitlint and git hooks ([ae668a2](https://github.com/l2p2egold/elemental-ascension/commit/ae668a2b51a7f68c5077ec4d4e255588d30ef90d))
- **tools:** add local guard to prevent pushing main ([6729a8e](https://github.com/l2p2egold/elemental-ascension/commit/6729a8e8d3635d8a9583a6e7c871b6403814157e))
- **tools:** hook debug ([8d606f0](https://github.com/l2p2egold/elemental-ascension/commit/8d606f0382549ce0fadf3b30462b09a154aa5ca3))
- **tools:** hook debug 2 ([e8a3cda](https://github.com/l2p2egold/elemental-ascension/commit/e8a3cda5dbb94db983f9cc55c009c53d9129e00d))
- **tools:** husky init shell-safe ([b15de46](https://github.com/l2p2egold/elemental-ascension/commit/b15de4618e20dafe45e14386573deda69bbe9b7a))
- **tools:** ignore node_modules and day7 backups ([1830d12](https://github.com/l2p2egold/elemental-ascension/commit/1830d12c00792b6b4e586c235d861490477cad3b))
- **tools:** modernize husky hooks and harden staged runners ([2a45d72](https://github.com/l2p2egold/elemental-ascension/commit/2a45d728d5bd342074c213e4121334239412586b))
- **tools:** restore husky hooks and move pre-push guard to husky ([2510b50](https://github.com/l2p2egold/elemental-ascension/commit/2510b50ea00f4b56fbdd5ad914030fea091a695c))
- track Assets/EA/Editor folder meta ([e504a07](https://github.com/l2p2egold/elemental-ascension/commit/e504a0715bcf960d7e7dcc9bf3829cd014316ac3))

### CI

- auto-delete .DS_Store then fail only if deletion is blocked ([bd71e3d](https://github.com/l2p2egold/elemental-ascension/commit/bd71e3dc3e2c39c4e127b36642e680869a59ecac))
- fail if .DS_Store files exist in repo ([80443e2](https://github.com/l2p2egold/elemental-ascension/commit/80443e280bdcdb91f65d9c87335eab43837d8e6f))

### Tests

- ensure required scenes are in Build Settings for headless runs ([e844d55](https://github.com/l2p2egold/elemental-ascension/commit/e844d55e9d64ca87f9b1b6420473ad46df4f0be4))
- log EAEnsureScenesInBuild verification in batchmode ([ce1aa3d](https://github.com/l2p2egold/elemental-ascension/commit/ce1aa3d162dee555c2d73b66842adb72db2b072e))
- log when EAEnsureScenesInBuild updates Build Settings ([9cb4175](https://github.com/l2p2egold/elemental-ascension/commit/9cb41753615914e287b89362b2c79170fd9723ab))
