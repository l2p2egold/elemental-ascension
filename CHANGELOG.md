# Changelog

## 1.0.0 (2026-01-09)


### Features

* **day0004:** runtime root + bootstrap auto-flow + scene flow PlayMode test ([3222bab](https://github.com/l2p2egold/elemental-ascension/commit/3222bab58d9919c9147af20089c760f127d6aeb1))
* **day0005:** scene router + scene constants + router PlayMode smoke test ([ae5e4be](https://github.com/l2p2egold/elemental-ascension/commit/ae5e4bedfe48d9663e0dac5b0465f80dee99b432))
* login health gate + auto-scaffold UI + continue to CharacterSelect ([d67e80d](https://github.com/l2p2egold/elemental-ascension/commit/d67e80dd9407c71b83947054c0f91c2d12f7f3e8))
* runtime client config + login /health probe + batch ensurers ([35dc835](https://github.com/l2p2egold/elemental-ascension/commit/35dc8355f385f81a5183646747e44dcf16aac0b6))
* scaffold CharacterSelect + HavenHub UI and navigation ([5baea2e](https://github.com/l2p2egold/elemental-ascension/commit/5baea2eee741ad300dea1f938493fd93d0ecf254))
* **server:** add hook validation ([684988b](https://github.com/l2p2egold/elemental-ascension/commit/684988b6ab748e537445d3caa94d6ef277d31674))


### Bug Fixes

* add EAHttp.CreateGet shim for LoginHealthProbe ([9ce4606](https://github.com/l2p2egold/elemental-ascension/commit/9ce4606388f57b9f84d276dfcb196e670bfc97e6))
* align LoginHealthProbe usings with actual EAConfig/EAHttp namespaces ([a39a620](https://github.com/l2p2egold/elemental-ascension/commit/a39a620cf1458a4830ec16bf8cd8e25a5603a0c8))
* allow EA_HEALTH_URL override and fallback for LoginHealthProbe ([5c274fc](https://github.com/l2p2egold/elemental-ascension/commit/5c274fc895052bdd274a9d8d896c5a80579a7967))
* correct EAEnsureScenesInBuild Debug.Log overload ([b1f56b2](https://github.com/l2p2egold/elemental-ascension/commit/b1f56b2a238701d31b2df3c188845217542099a0))
* **day0002:** make ci_verify compatible with macOS bash 3.2 ([5226b49](https://github.com/l2p2egold/elemental-ascension/commit/5226b49bf7a516b4e3d5136e5e1a65b212858ba3))
* **day0003:** compile PlayMode tests via asmdef + guard test code ([c333f92](https://github.com/l2p2egold/elemental-ascension/commit/c333f9219cf4128ab775dfc842b143dccd21246f))
* **day0003:** make PlayMode smoke test independent of EA runtime namespaces ([486536d](https://github.com/l2p2egold/elemental-ascension/commit/486536de0bbb8110e9f05ea7025820bb0270ad51))
* **day0003:** make PlayMode smoke test independent of EA runtime namespaces ([e95c5ec](https://github.com/l2p2egold/elemental-ascension/commit/e95c5ec9cdced7472c6e5323cfc33a80cb982450))
* **day0004:** update bootstrap smoke test to tolerate auto-flow ([c4578ba](https://github.com/l2p2egold/elemental-ascension/commit/c4578ba5fef43e25675577e8396db1fd1383924c))
* **day0005:** add EA.Scenes asmdef and reference it from PlayMode tests ([ad8918d](https://github.com/l2p2egold/elemental-ascension/commit/ad8918d3b35eae9f817a32aca305ef4dde56332b))
* **day0005:** expose EA.Scenes to PlayMode tests (namespaces + asmdef refs) ([8b2a872](https://github.com/l2p2egold/elemental-ascension/commit/8b2a872fd5dbdafcd4b8f5422b85cfa3680ee11b))
* **day0005:** namespace scenes router + make router smoke test compile ([93f9c6e](https://github.com/l2p2egold/elemental-ascension/commit/93f9c6e16ee66a75b13b4c01d80d49a4fa8a17d7))
* make LoginHealthProbe debug dump field-name agnostic ([671f85c](https://github.com/l2p2egold/elemental-ascension/commit/671f85c8ed8d2272afaf04fd391f239788eefe1c))
* remove DontDestroyOnLoad from editor login scene wiring ([e219ad3](https://github.com/l2p2egold/elemental-ascension/commit/e219ad381124b282b3c07129ec4e926b6109f08c))
* Unity 6 built-in font uses LegacyRuntime.ttf (not Arial.ttf) ([7d86959](https://github.com/l2p2egold/elemental-ascension/commit/7d869590f289515a20262a16ad7628af4358aedd))
* Unity-safe playmode state handling in probe dump runner ([c9d9314](https://github.com/l2p2egold/elemental-ascension/commit/c9d9314e4b1661379dc0fda047a8a32d7d3c7255))
