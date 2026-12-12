# Changelog

## [0.16.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.15.0...v0.16.0) (2026-12-12)


### Features

* **memory:** limit the entry files of one call to 100 MB ([2cd8b06](https://github.com/bem-team/bem-csharp-sdk/commit/2cd8b0684c2e1b3007f455d8af6eccba08a56a00))
* multiple API key management and permission enforcement ([3d7d9a6](https://github.com/bem-team/bem-csharp-sdk/commit/3d7d9a6e231acf40a787ba644461ad830483145e))

## [0.15.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.14.1...v0.15.0) (2026-12-04)


### ⚠ BREAKING CHANGES

* **functions:** remove preCount

### Features

* a super extract toggle on extract functions ([beab145](https://github.com/bem-team/bem-csharp-sdk/commit/beab145dd36764d6d62156f091d557fd9f8e86c6))
* **classify:** add support for Typesafe's Jev ([766baa6](https://github.com/bem-team/bem-csharp-sdk/commit/766baa6d67f66623389b9c6e12eb9b45bce6850a))
* **classify:** classify PDFs and images on Jev natively, without OCR ([a6d44bb](https://github.com/bem-team/bem-csharp-sdk/commit/a6d44bb1056b21955b54cc017506f1fcd83d94e1))
* **eval:** collapse evaluation to the 0.2.0 grader ([d871120](https://github.com/bem-team/bem-csharp-sdk/commit/d871120811a71c8436800e6e385684e07bced8eb))
* **functions:** remove preCount ([df0e9c2](https://github.com/bem-team/bem-csharp-sdk/commit/df0e9c2c56f5dd042aa99cb6cf7d6d7604a28145))
* **split:** split PDFs on Jev, with confidence and probabilities per item ([fbbcf90](https://github.com/bem-team/bem-csharp-sdk/commit/fbbcf908834d0497beb55abc55e46ae8a282bbee))


### Bug Fixes

* **sdk:** send the memory entry create as JSON in every SDK ([6d8317b](https://github.com/bem-team/bem-csharp-sdk/commit/6d8317bc3f7958ec9df67940e34cb6775a5c37e5))

## [0.14.1](https://github.com/bem-team/bem-csharp-sdk/compare/v0.14.0...v0.14.1) (2026-08-27)


### Bug Fixes

* send workflow call as application/json in the C# SDK ([20fa9d4](https://github.com/bem-team/bem-csharp-sdk/commit/20fa9d4807b817586065cb8147808bae35939e29))


### Styles

* run csharpier on WorkflowCallParamsTest.cs ([4c7ff55](https://github.com/bem-team/bem-csharp-sdk/commit/4c7ff558f7a25088c106fdc3fc3ebe143ad43fda))

## [0.14.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.13.0...v0.14.0) (2026-08-19)


### ⚠ BREAKING CHANGES

* BucketService.List, CollectionService.List and ViewService.List now return page types instead of response classes, and ListAutoPaging variants are available for iteration. Code that called List and read the collection off the old response object will not compile.

### Features

* paginate bucket, collection and view list methods ([b91b385](https://github.com/bem-team/bem-csharp-sdk/commit/b91b385aed3a4178b0986a1c13df5f9a8aef1581))

## 0.13.0 (2026-08-17)

Full Changelog: [v0.12.0...v0.13.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.12.0...v0.13.0)

### Features

* **api:** api update ([454a3f6](https://github.com/bem-team/bem-csharp-sdk/commit/454a3f60790cd62fe11acde59ff00585cf14ac86))
* **api:** manual updates ([286cccb](https://github.com/bem-team/bem-csharp-sdk/commit/286cccbbb8c18332c6513bc936187896c762d702))

## 0.12.0 (2026-08-12)

Full Changelog: [v0.11.0...v0.12.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.11.0...v0.12.0)

### Features

* **api:** api update ([a33701b](https://github.com/bem-team/bem-csharp-sdk/commit/a33701ba5ad954bb4d5877319b64dae2e67d5e1e))
* **api:** api update ([8ac2f08](https://github.com/bem-team/bem-csharp-sdk/commit/8ac2f089b5439e779cafcf519f1890ddbdadb75b))
* **api:** api update ([7e3f8f0](https://github.com/bem-team/bem-csharp-sdk/commit/7e3f8f0d5c1af8c9d21ea230da27e63b4177cff8))
* **api:** api update ([eab5bc5](https://github.com/bem-team/bem-csharp-sdk/commit/eab5bc5b12fc3d8e5ccd5f4d2318cda20c47d87c))
* **api:** api update ([0382641](https://github.com/bem-team/bem-csharp-sdk/commit/0382641731a0610ab74f64a942e25548013c02c2))
* **api:** api update ([e579c6c](https://github.com/bem-team/bem-csharp-sdk/commit/e579c6c6a17595a31a33512b707b31a836600397))
* **api:** api update ([e8c9f5b](https://github.com/bem-team/bem-csharp-sdk/commit/e8c9f5b849e11dc43ca035a677a02f26a00d7712))
* **api:** api update ([0d79d2d](https://github.com/bem-team/bem-csharp-sdk/commit/0d79d2d17da2db50d8790125160fece7e9ebda42))
* **api:** api update ([4235bc5](https://github.com/bem-team/bem-csharp-sdk/commit/4235bc530d183a498f76dd38fb2c4cee9e61996b))
* **api:** api update ([69862fc](https://github.com/bem-team/bem-csharp-sdk/commit/69862fc98b6e183fd9e2d1dd98e24601a020f4a7))
* **api:** api update ([6aa09c6](https://github.com/bem-team/bem-csharp-sdk/commit/6aa09c6579ab2e46621d651d750a76c4d53935a9))
* **api:** api update ([8f6ee08](https://github.com/bem-team/bem-csharp-sdk/commit/8f6ee08a205f61819475a586bec6b00bbb6d0469))
* **api:** api update ([1412f7e](https://github.com/bem-team/bem-csharp-sdk/commit/1412f7e0e5c7a2a24645abd4e55619c6d37cac43))
* **api:** api update ([e7f4c69](https://github.com/bem-team/bem-csharp-sdk/commit/e7f4c69213c6682816bc17ae11c82dd3131fc100))
* **api:** api update ([eb8eef1](https://github.com/bem-team/bem-csharp-sdk/commit/eb8eef1e3b80c31100f49cc271d9bfa094f19b72))
* **api:** api update ([228c909](https://github.com/bem-team/bem-csharp-sdk/commit/228c909e85783cc127dea93fa7ad949a0c92e965))
* **api:** api update ([e6b45e3](https://github.com/bem-team/bem-csharp-sdk/commit/e6b45e3882991da48a7aeacdc974c5940a01e81c))
* **api:** api update ([8f1a30f](https://github.com/bem-team/bem-csharp-sdk/commit/8f1a30f3fabac091c706f2913fac8cc53ea08788))
* **api:** function regression and view endpoint support ([e8b5e2e](https://github.com/bem-team/bem-csharp-sdk/commit/e8b5e2ec02f7d396c4679463fc138429d9ddd44a))
* **api:** manual updates ([efd3adc](https://github.com/bem-team/bem-csharp-sdk/commit/efd3adc4a28b7a7c3bec3ec42aa3fcbdaf8ea89e))
* **api:** memory v1 and bulk scoring updates ([42868fc](https://github.com/bem-team/bem-csharp-sdk/commit/42868fc78a96aee8b1a4b33e475209bff6598f0d))
* **stlc:** configurable CI runner and private-production-repo support in workflow templates ([8f5f3dd](https://github.com/bem-team/bem-csharp-sdk/commit/8f5f3ddc9830bbeec0ee0c9bf479f1969aeee747))


### Bug Fixes

* **client:** tolerate JSON null in required untyped fields and prefer more specific union variants ([a4a6e3a](https://github.com/bem-team/bem-csharp-sdk/commit/a4a6e3a6570a5e3b06b09dc3a546c9436ee557f8))
* **csharp:** resolve ambiguity in parsing query strings ([b90de20](https://github.com/bem-team/bem-csharp-sdk/commit/b90de2024be1d2586790c1581b8f49c01c03f180))

## 0.11.0 (2026-05-14)

Full Changelog: [v0.10.1...v0.11.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.10.1...v0.11.0)

### Features

* **api:** api update ([5862fec](https://github.com/bem-team/bem-csharp-sdk/commit/5862fecad7a8592b714a46cee0e655405151fbfc))

## 0.10.1 (2026-05-13)

Full Changelog: [v0.10.0...v0.10.1](https://github.com/bem-team/bem-csharp-sdk/compare/v0.10.0...v0.10.1)

### Bug Fixes

* **internal:** disable default HttpClient timeout as we have our own ([517ee95](https://github.com/bem-team/bem-csharp-sdk/commit/517ee959ec0e6f8a1996c15165729fd21b982ad8))

## 0.10.0 (2026-05-07)

Full Changelog: [v0.9.0...v0.10.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.9.0...v0.10.0)

### Features

* **api:** add new resources and webhook support ([5cf7c0d](https://github.com/bem-team/bem-csharp-sdk/commit/5cf7c0de5296a5ef098026dcfe9417771647f3f8))
* **api:** api update ([12e08df](https://github.com/bem-team/bem-csharp-sdk/commit/12e08df2fb435e5a9b6d9cb061900e063f1a77d9))

## 0.9.0 (2026-05-04)

Full Changelog: [v0.8.0...v0.9.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.8.0...v0.9.0)

### Features

* **api:** api update ([2dbedab](https://github.com/bem-team/bem-csharp-sdk/commit/2dbedab4c9b2c876ae8af7b1118959c920c8e369))
* **api:** api update ([5b969ed](https://github.com/bem-team/bem-csharp-sdk/commit/5b969edc6ea59d73775493901ec8a8860052f558))

## 0.8.0 (2026-04-29)

Full Changelog: [v0.7.0...v0.8.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.7.0...v0.8.0)

### Features

* **api:** api update ([40b892c](https://github.com/bem-team/bem-csharp-sdk/commit/40b892c9548c74ae4bb95652166570dca04097d5))

## 0.7.0 (2026-04-28)

Full Changelog: [v0.6.0...v0.7.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.6.0...v0.7.0)

### Features

* support setting headers via env ([7be31a2](https://github.com/bem-team/bem-csharp-sdk/commit/7be31a2e4f5cb72804b0f6aec16c068bb828ea49))

## 0.6.0 (2026-04-28)

Full Changelog: [v0.5.0...v0.6.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.5.0...v0.6.0)

### Features

* **api:** api update ([da9c4cb](https://github.com/bem-team/bem-csharp-sdk/commit/da9c4cb6aa13be33c77da555b87c5f85f7b2e0e8))
* **api:** new filesystem and eval endpoints ([00e7600](https://github.com/bem-team/bem-csharp-sdk/commit/00e760080335317b676e9cc21ac10c3670369454))

## 0.5.0 (2026-04-23)

Full Changelog: [v0.4.0...v0.5.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.4.0...v0.5.0)

### Features

* **api:** new endpoints ([3843f8d](https://github.com/bem-team/bem-csharp-sdk/commit/3843f8d34fe5ebba379b65ff2a904acd109f42fe))

## 0.4.0 (2026-04-22)

Full Changelog: [v0.3.0...v0.4.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.3.0...v0.4.0)

### Features

* **api:** manual updates ([582b3cf](https://github.com/bem-team/bem-csharp-sdk/commit/582b3cf49252a9a8e5e1e87d70c944c1055e1eb0))

## 0.3.0 (2026-04-20)

Full Changelog: [v0.2.0...v0.3.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.2.0...v0.3.0)

### Features

* **api:** api update ([9ab1e39](https://github.com/bem-team/bem-csharp-sdk/commit/9ab1e39576cee82a8a69b075d2f044c6c01da94a))
* **api:** api update ([177684d](https://github.com/bem-team/bem-csharp-sdk/commit/177684d89bd0a84bd2920880bf3c6bf8f42e6cb6))
* **api:** fix model references in Stainless config ([f47380f](https://github.com/bem-team/bem-csharp-sdk/commit/f47380ffecdeb51adeb551e4ab65050e09c11159))

## 0.2.0 (2026-04-17)

Full Changelog: [v0.1.0...v0.2.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.1.0...v0.2.0)

### Features

* **api:** manual updates ([a0e1775](https://github.com/bem-team/bem-csharp-sdk/commit/a0e17755637a973501e11193b9ee873615cbf4f5))

## 0.1.0 (2026-04-17)

Full Changelog: [v0.0.1...v0.1.0](https://github.com/bem-team/bem-csharp-sdk/compare/v0.0.1...v0.1.0)

### Features

* **api:** add new infer-schema endpoint ([9cc9ef8](https://github.com/bem-team/bem-csharp-sdk/commit/9cc9ef8bd67bef5c7b753e4725baff3dd12f29d6))
* **api:** api update ([8065d9e](https://github.com/bem-team/bem-csharp-sdk/commit/8065d9e56eca93020703cede0c7ab528f5bf7666))
* **api:** api update ([c585198](https://github.com/bem-team/bem-csharp-sdk/commit/c5851985fc9f892f57cb86d1f97642cd9e61cb9f))
* **api:** api update ([20ada92](https://github.com/bem-team/bem-csharp-sdk/commit/20ada92bc11ce101ecea663741e0222dd66c456a))
* **api:** api update ([96b06b2](https://github.com/bem-team/bem-csharp-sdk/commit/96b06b2f49d0877b92ee6e000d78ce9b40a45d2b))
* **api:** api update ([15a4a08](https://github.com/bem-team/bem-csharp-sdk/commit/15a4a08e7aa775080b7593101ad6ca30fe0ecdfe))
* **api:** api update ([dd63ccb](https://github.com/bem-team/bem-csharp-sdk/commit/dd63ccbffd89f0b6155958f9dd5eabac524d972b))
* **api:** api update ([c96bbdb](https://github.com/bem-team/bem-csharp-sdk/commit/c96bbdbd49ea824b3c30ec00014f0b6a8cbe71ea))
* **api:** api update ([2a0eaa0](https://github.com/bem-team/bem-csharp-sdk/commit/2a0eaa0d17244aa222021e0d41aabff7d197140b))
* **api:** api update ([2b433a6](https://github.com/bem-team/bem-csharp-sdk/commit/2b433a671c5eed9b0be18c56ee7b37fb65ef531a))
* **api:** fix workflow references in Stainless config ([5c79797](https://github.com/bem-team/bem-csharp-sdk/commit/5c797976851002f09266db980c0ddd38dd8edb4f))


### Bug Fixes

* **csharp:** fix cursor extraction for paginated union types ([8dd06cf](https://github.com/bem-team/bem-csharp-sdk/commit/8dd06cffae9860034302aa86563f98f3ff0f11d9))
* **tests:** round-trip urls correctly ([a7b819a](https://github.com/bem-team/bem-csharp-sdk/commit/a7b819a22fff89db8965661dbd0dd18e6abecf44))


### Chores

* configure new SDK language ([c3a557f](https://github.com/bem-team/bem-csharp-sdk/commit/c3a557f979385496a04a6bfaa1318f0fa5ca086a))
* update SDK settings ([0a3e57d](https://github.com/bem-team/bem-csharp-sdk/commit/0a3e57d60f5835a23e48fab9bfc600cc59bed24e))
