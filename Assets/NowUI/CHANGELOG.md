## [1.24.1](https://github.com/BlenMiner/NowUI/compare/nowui-v1.24.0...nowui-v1.24.1) (2026-12-22)


### Bug Fixes

* stop SDF shader from crashing FXC in player builds ([11bed66](https://github.com/BlenMiner/NowUI/commit/11bed66d83fe0b2b500ec406807a9f92a6ad1ef2))

# [1.24.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.23.2...nowui-v1.24.0) (2026-11-26)


### Features

* NowCapture API for observing what hosts draw ([ba927b0](https://github.com/BlenMiner/NowUI/commit/ba927b07d339ee41dbfac126175c9d052d910cd6))

## [1.23.2](https://github.com/BlenMiner/NowUI/compare/nowui-v1.23.1...nowui-v1.23.2) (2026-11-01)


### Bug Fixes

* initialize SDF shader locals for Metal ([3dbf80f](https://github.com/BlenMiner/NowUI/commit/3dbf80f1a6c8c6acebf61849c0737367e5c23687))

## [1.23.1](https://github.com/BlenMiner/NowUI/compare/nowui-v1.23.0...nowui-v1.23.1) (2026-09-26)


### Performance Improvements

* skip clipped controls, labels and rects; bulk text under uniform transforms ([18ced11](https://github.com/BlenMiner/NowUI/commit/18ced115ca45392a939d621970676d2f9e94d831))

# [1.23.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.22.0...nowui-v1.23.0) (2026-09-25)


### Features

* **sdf:** gradient fills, arc caps, clock sweeps, group transforms, nested graphs, second shadow ([8dcaa6d](https://github.com/BlenMiner/NowUI/commit/8dcaa6d9607526ed3eb447c966f338bb2af6501e))

# [1.22.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.21.0...nowui-v1.22.0) (2026-09-25)


### Features

* control Measure(), rect splits, rich-text alignment, text value transitions ([891d5ab](https://github.com/BlenMiner/NowUI/commit/891d5ab9063e90b08c1b1839614bf6d9b6ee3466))

# [1.21.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.20.0...nowui-v1.21.0) (2026-09-25)


### Features

* outline-only rects, radio groups, badge colors, grid lines, gradients placed in pixels ([e35be63](https://github.com/BlenMiner/NowUI/commit/e35be6394471cb6aed654a7fc8b6351264feddca))

# [1.20.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.19.5...nowui-v1.20.0) (2026-09-25)


### Features

* drop shadows, color helpers, wrapping rows, labelled sliders, keyframes, auto deformer subdivision ([ebaf158](https://github.com/BlenMiner/NowUI/commit/ebaf158c1bd8fd1cc077115c3ff07a912491936e))

## [1.19.5](https://github.com/BlenMiner/NowUI/compare/nowui-v1.19.4...nowui-v1.19.5) (2026-09-25)


### Performance Improvements

* faster glyph baking (culled SDF field, direct page writes, row-band uploads) ([06bdd7a](https://github.com/BlenMiner/NowUI/commit/06bdd7aeb7db2c78feb07e76dd349785d816262e))

## [1.19.4](https://github.com/BlenMiner/NowUI/compare/nowui-v1.19.3...nowui-v1.19.4) (2026-09-25)


### Bug Fixes

* font artifacts ([80d87b6](https://github.com/BlenMiner/NowUI/commit/80d87b662b78768d86c9b979970b8d322de81e4a))

## [1.19.3](https://github.com/BlenMiner/NowUI/compare/nowui-v1.19.2...nowui-v1.19.3) (2026-09-25)


### Bug Fixes

* render Now.Gradient in the native and browser hosts ([209503d](https://github.com/BlenMiner/NowUI/commit/209503d321b23a4f58913ca61127597becbff344))

## [1.19.2](https://github.com/BlenMiner/NowUI/compare/nowui-v1.19.1...nowui-v1.19.2) (2026-09-11)


### Bug Fixes

* editor scrolling ([3279537](https://github.com/BlenMiner/NowUI/commit/32795372a850e120e3577e3261048c844a00f62a))

## [1.19.1](https://github.com/BlenMiner/NowUI/compare/nowui-v1.19.0...nowui-v1.19.1) (2026-09-10)


### Bug Fixes

* agent guidance documentation ([ed7035b](https://github.com/BlenMiner/NowUI/commit/ed7035b3f40d7ae4f12801a8b5595b86daec8e7c))

# [1.19.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.18.0...nowui-v1.19.0) (2026-09-10)


### Features

* NowUI CLI ([c76d800](https://github.com/BlenMiner/NowUI/commit/c76d8004bb136d5d61917d58ef0ee6727ecfcc4e))

# [1.18.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.17.0...nowui-v1.18.0) (2026-09-10)


### Features

* change wasm for native C# (not dependent on Unity3D) ([4d46f58](https://github.com/BlenMiner/NowUI/commit/4d46f582ae2f09c977388df53c2f531dd072b41f))


### Performance Improvements

* **web:** hand WebGL a view onto the wasm heap instead of a copy of it ([435ca1e](https://github.com/BlenMiner/NowUI/commit/435ca1e3b1a9ae7f739f6df9ac30becbb24f6cce))

# [1.17.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.16.0...nowui-v1.17.0) (2026-09-10)


### Features

* **web:** mirror the C# docs browser, and stop waiting on an index to draw it ([9774e49](https://github.com/BlenMiner/NowUI/commit/9774e4954be219e7aa1beac41ee7755e86e97bdb))


### Performance Improvements

* **markdown:** cull off-screen ops, and stop ui.rule taking the frame down ([1103ea4](https://github.com/BlenMiner/NowUI/commit/1103ea403594c252db5703944dc05fdc94a15d8c))
* **web:** compile the browser bundle AOT instead of running it interpreted ([052e3bb](https://github.com/BlenMiner/NowUI/commit/052e3bb80ca7d094f7c14233daab2d90186503fb))

# [1.16.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.15.0...nowui-v1.16.0) (2026-09-09)


### Features

* **web:** ship a server with the bundle so the Editor is not needed to show a prototype ([d708103](https://github.com/BlenMiner/NowUI/commit/d708103c4e8878807d0fc9527478cc9175133fb0))

# [1.15.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.14.1...nowui-v1.15.0) (2026-09-09)


### Bug Fixes

* **draw:** fit sub-pixel texture windows at their true aspect ([b44c968](https://github.com/BlenMiner/NowUI/commit/b44c968b3d1a99df7ec4e866cd1f7d363b3466c2))
* **images:** give fetched pictures a mip chain, and stop the shim discarding it ([897c136](https://github.com/BlenMiner/NowUI/commit/897c136390f08e26e4fdf69cc9213a0ee359eebb))


### Features

* **web:** draw images and Lottie from URLs, and serve the project's assets to the preview ([3a7b0e9](https://github.com/BlenMiner/NowUI/commit/3a7b0e907a858b938205d541abecaca7101dab07))
* **web:** give ui.image a fit mode, and add cover to NowUI ([33e61f1](https://github.com/BlenMiner/NowUI/commit/33e61f1d16736f6edcc79bc2d1d4f997dde251c6))

## [1.14.1](https://github.com/BlenMiner/NowUI/compare/nowui-v1.14.0...nowui-v1.14.1) (2026-09-09)


### Performance Improvements

* decrease webgl time to first draw ([b28cdef](https://github.com/BlenMiner/NowUI/commit/b28cdefabcf44c7357518a463eddd428f0ae8039))

# [1.14.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.13.0...nowui-v1.14.0) (2026-09-09)


### Bug Fixes

* drain popup latches on every live pass and guard the file picker commit ([4747f32](https://github.com/BlenMiner/NowUI/commit/4747f3265809ac5df77de07ca8faa93e2bf51f5c))
* only let a page-owning theme set the clear colour, and stop the drawing sample labelling controls that have none ([d2b20b9](https://github.com/BlenMiner/NowUI/commit/d2b20b91d6f1f985b2c3b6b16ae3fd75c8360c72))
* refuse options and values that would be silently ignored, and clear to the theme the frame actually used ([4f429f1](https://github.com/BlenMiner/NowUI/commit/4f429f1810f8b72264775657023080e9162a0542))
* report time picker changes from the live pass, not the discarded measure pass ([1edd44c](https://github.com/BlenMiner/NowUI/commit/1edd44c596ca63d2be9f4b6089414d6231db4ff0))


### Features

* browser host, WebGL2 backend and JavaScript API for NowUI ([d6d4a7d](https://github.com/BlenMiner/NowUI/commit/d6d4a7d99e609f90a891d487e9fb2cb05bb4de00))
* engine-free build of the NowUI core ([040d11d](https://github.com/BlenMiner/NowUI/commit/040d11d8244744d67f1c36561751f47ea102a40b))
* ship a precompiled browser bundle in the package and give the JavaScript surface drawing primitives ([7d94cb6](https://github.com/BlenMiner/NowUI/commit/7d94cb669cc4dfde00e4a8109d9cee4e58e297d3))


### Performance Improvements

* compress the shipped web bundle and drop unread font tables, from 8.17 MB to 2.35 MB ([8496434](https://github.com/BlenMiner/NowUI/commit/8496434f01195b30c643470fb057a714c7255f54))
* halve the glyph cell and drop the pre-baked atlases, bundle 3.42MB to 2.51MB and first frame 426ms to 108ms ([775d1ff](https://github.com/BlenMiner/NowUI/commit/775d1fff7a290b2115f4b547782a2a35e13a8fa8))
* pre-bake ASCII atlas pages and link the native msdf rasterizer, first frame 2061ms to 474ms ([a474c37](https://github.com/BlenMiner/NowUI/commit/a474c3722ce4b5714317afb282cdb2d525f71947))

# [1.13.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.12.0...nowui-v1.13.0) (2026-09-08)


### Features

* bake authored glyph pages into NowFont assets ([3386836](https://github.com/BlenMiner/NowUI/commit/3386836e7d4f2c6d97f230950fd8cb4a5a9591a4))

# [1.12.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.11.8...nowui-v1.12.0) (2026-09-07)


### Features

* preview NowUI hosts in the Inspector ([cbe0c28](https://github.com/BlenMiner/NowUI/commit/cbe0c289d63017521aa252970abb217935118e83))

## [1.11.8](https://github.com/BlenMiner/NowUI/compare/nowui-v1.11.7...nowui-v1.11.8) (2026-09-06)


### Bug Fixes

* let NowLayoutVisualElement report its content size so auto-sized UI ([10e1e9a](https://github.com/BlenMiner/NowUI/commit/10e1e9a545cd676f54c415c26ea902d1f1049146))

## [1.11.7](https://github.com/BlenMiner/NowUI/compare/nowui-v1.11.6...nowui-v1.11.7) (2026-09-06)


### Bug Fixes

* unity 6.6 compatibility ([b419804](https://github.com/BlenMiner/NowUI/commit/b419804e1371e6b2c0486511861f57b3e5c9722a))

## [1.11.6](https://github.com/BlenMiner/NowUI/compare/nowui-v1.11.5...nowui-v1.11.6) (2026-09-06)


### Bug Fixes

* simplify AI guidance and prevent ambiguous skill installs ([09323d9](https://github.com/BlenMiner/NowUI/commit/09323d97640ee968efee3cd61be7b0f0b20bbae4))

## [1.11.5](https://github.com/BlenMiner/NowUI/compare/nowui-v1.11.4...nowui-v1.11.5) (2026-09-06)


### Performance Improvements

* graph evaluation improvements; improved GC regression tests ([9c1e48b](https://github.com/BlenMiner/NowUI/commit/9c1e48b12833a2b8f289e94fba7ac2e3471f445f))

## [1.11.4](https://github.com/BlenMiner/NowUI/compare/nowui-v1.11.3...nowui-v1.11.4) (2026-09-06)


### Performance Improvements

* peformance pass ([76629a4](https://github.com/BlenMiner/NowUI/commit/76629a4eca49b6226ac9777ff767418f3a25936a))

## [1.11.3](https://github.com/BlenMiner/NowUI/compare/nowui-v1.11.2...nowui-v1.11.3) (2026-09-03)


### Bug Fixes

* Graph() and Morph() placed after inline primitives lost their pending operation ([bd3a4ec](https://github.com/BlenMiner/NowUI/commit/bd3a4ec6e37430609d6a737ba8f9eb89ed6c2950))

## [1.11.2](https://github.com/BlenMiner/NowUI/compare/nowui-v1.11.1...nowui-v1.11.2) (2026-09-03)


### Bug Fixes

* sdf image blending ([8402e62](https://github.com/BlenMiner/NowUI/commit/8402e62f331892800821f74cec046a926e7066b2))

## [1.11.1](https://github.com/BlenMiner/NowUI/compare/nowui-v1.11.0...nowui-v1.11.1) (2026-09-03)


### Bug Fixes

* allow N textures for the SDF image drawer ([431664b](https://github.com/BlenMiner/NowUI/commit/431664bf2ee1ec1d853eab56801236bf4a9c2438))

# [1.11.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.10.6...nowui-v1.11.0) (2026-09-03)


### Features

* bake SDF from image ([7d0b5a8](https://github.com/BlenMiner/NowUI/commit/7d0b5a8683f3b1efd66aade748431c7b52db659b))

## [1.10.6](https://github.com/BlenMiner/NowUI/compare/nowui-v1.10.5...nowui-v1.10.6) (2026-08-31)


### Bug Fixes

* VR blurry background ([3d8cf0f](https://github.com/BlenMiner/NowUI/commit/3d8cf0f4c9ac6774439a58e17ed15f35b88cbc43))

## [1.10.5](https://github.com/BlenMiner/NowUI/compare/nowui-v1.10.4...nowui-v1.10.5) (2026-08-31)


### Bug Fixes

* render in both eyes under XR single pass instanced ([5b0cfe3](https://github.com/BlenMiner/NowUI/commit/5b0cfe3cd9a3e67a275f053f0a1677bf4b8ffd67))

## [1.10.4](https://github.com/BlenMiner/NowUI/compare/nowui-v1.10.3...nowui-v1.10.4) (2026-08-30)


### Bug Fixes

* text layout when used in SDF scenes ([25e6338](https://github.com/BlenMiner/NowUI/commit/25e6338431c829f7f77cf7b0c85ca52121d040e1))

## [1.10.3](https://github.com/BlenMiner/NowUI/compare/nowui-v1.10.2...nowui-v1.10.3) (2026-08-30)


### Bug Fixes

* SDF and font margins ([a1abc43](https://github.com/BlenMiner/NowUI/commit/a1abc437b710a9e62655e89c0ae67e823e92226b))

## [1.10.2](https://github.com/BlenMiner/NowUI/compare/nowui-v1.10.1...nowui-v1.10.2) (2026-08-30)


### Bug Fixes

* font outline + sdf padding improvements ([b5840e8](https://github.com/BlenMiner/NowUI/commit/b5840e8121cafdc45dd1c63745e69fdee4cbeeaa))

## [1.10.1](https://github.com/BlenMiner/NowUI/compare/nowui-v1.10.0...nowui-v1.10.1) (2026-08-30)


### Bug Fixes

* adaptable font margins ([3e73447](https://github.com/BlenMiner/NowUI/commit/3e734476ef8e16fa7b62b0e4fe4a55634e68b168))

# [1.10.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.9.6...nowui-v1.10.0) (2026-08-30)


### Features

* more languages out of the box (korean, simplified chinese, arabic) ([9c58111](https://github.com/BlenMiner/NowUI/commit/9c581119228493c31553d87f78ccdf56a7f93ec8))

## [1.9.6](https://github.com/BlenMiner/NowUI/compare/nowui-v1.9.5...nowui-v1.9.6) (2026-08-29)


### Bug Fixes

* **editor-theme:** match Unity editor dark visuals ([41e1b4e](https://github.com/BlenMiner/NowUI/commit/41e1b4e6401615550ba9853fd5b4b85febecc96a))

## [1.9.5](https://github.com/BlenMiner/NowUI/compare/nowui-v1.9.4...nowui-v1.9.5) (2026-08-29)


### Bug Fixes

* patch editor theme to match closer ([93bd711](https://github.com/BlenMiner/NowUI/commit/93bd7114c21abc8a2412be43a78a2378c1b83e6a))

## [1.9.4](https://github.com/BlenMiner/NowUI/compare/nowui-v1.9.3...nowui-v1.9.4) (2026-08-29)


### Bug Fixes

* new dark unity editor theme ([4c23bff](https://github.com/BlenMiner/NowUI/commit/4c23bff5b51b7c7e7838096b18f80c31df1cc2cd))

## [1.9.3](https://github.com/BlenMiner/NowUI/compare/nowui-v1.9.2...nowui-v1.9.3) (2026-08-29)


### Bug Fixes

* material theme improvements ([eaa26a1](https://github.com/BlenMiner/NowUI/commit/eaa26a150563abdc746c35b06451fec48b88dff5))

## [1.9.2](https://github.com/BlenMiner/NowUI/compare/nowui-v1.9.1...nowui-v1.9.2) (2026-08-29)


### Bug Fixes

* more file dialog improvemenmts ([1b3553d](https://github.com/BlenMiner/NowUI/commit/1b3553d41cc5d1d2d08c7d5f0552980e62c77aaf))

## [1.9.1](https://github.com/BlenMiner/NowUI/compare/nowui-v1.9.0...nowui-v1.9.1) (2026-08-26)


### Bug Fixes

* preset folders in file picker ([675cad6](https://github.com/BlenMiner/NowUI/commit/675cad6fdee1ed824ecb97f985824f139daad88d))

# [1.9.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.8.5...nowui-v1.9.0) (2026-08-26)


### Features

* file dialog zoom level ([ca44d28](https://github.com/BlenMiner/NowUI/commit/ca44d280a3dbfbe5bec246872fd9b1f933c6492b))

## [1.8.5](https://github.com/BlenMiner/NowUI/compare/nowui-v1.8.4...nowui-v1.8.5) (2026-08-23)


### Bug Fixes

* BREAKING CHANGE reworking how auto IDs work and other input related fixes ([4895db2](https://github.com/BlenMiner/NowUI/commit/4895db2963dde365038edd73605ebed4d25806df))

## [1.8.4](https://github.com/BlenMiner/NowUI/compare/nowui-v1.8.3...nowui-v1.8.4) (2026-08-22)


### Bug Fixes

* wrong context-menu and input consumption ([01624a9](https://github.com/BlenMiner/NowUI/commit/01624a9d4829176ee06d862c7ac6a472cc97a6d8))

## [1.8.3](https://github.com/BlenMiner/NowUI/compare/nowui-v1.8.2...nowui-v1.8.3) (2026-08-20)


### Bug Fixes

* out the box japanese support ([a066d24](https://github.com/BlenMiner/NowUI/commit/a066d24bb0e6b083540fd80fc90e0e78e9908804))

## [1.8.2](https://github.com/BlenMiner/NowUI/compare/nowui-v1.8.1...nowui-v1.8.2) (2026-08-19)


### Bug Fixes

* add context to the preprocessor ([eea7cb6](https://github.com/BlenMiner/NowUI/commit/eea7cb6b99f43fbd1a7c3541bb04ed4620a81aae))

## [1.8.1](https://github.com/BlenMiner/NowUI/compare/nowui-v1.8.0...nowui-v1.8.1) (2026-08-17)


### Bug Fixes

* richtext bugs ([31844d7](https://github.com/BlenMiner/NowUI/commit/31844d759906bf750450ec92b6f6a6ec834eb25a))

# [1.8.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.7.1...nowui-v1.8.0) (2026-08-17)


### Features

* TextPreprocessor ([83ce8b6](https://github.com/BlenMiner/NowUI/commit/83ce8b636097304268115455148581e12cb55c45))

## [1.7.1](https://github.com/BlenMiner/NowUI/compare/nowui-v1.7.0...nowui-v1.7.1) (2026-08-14)


### Bug Fixes

* deps ([6c449c7](https://github.com/BlenMiner/NowUI/commit/6c449c7340ba6f6aed5c49eb4147fbf9f77bb809))

# [1.7.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.6.1...nowui-v1.7.0) (2026-08-14)


### Features

* text animations and gradients ([0c52a99](https://github.com/BlenMiner/NowUI/commit/0c52a999f6362b380528f4b6ef4a0051da097908))

## [1.6.1](https://github.com/BlenMiner/NowUI/compare/nowui-v1.6.0...nowui-v1.6.1) (2026-08-14)


### Bug Fixes

* Horizontal/Vertical aliases ([f33a759](https://github.com/BlenMiner/NowUI/commit/f33a7598cd379a8dd069ff69aeb68d7249b1c475))

# [1.6.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.5.0...nowui-v1.6.0) (2026-08-13)


### Features

* **sdf:** rotate text runs around shared center ([438f7e4](https://github.com/BlenMiner/NowUI/commit/438f7e43130982a0b49e64f2208c9d3d66cc19a4))

# [1.5.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.4.0...nowui-v1.5.0) (2026-08-13)


### Features

* **sdf:** add planar primitives and composable rotations ([9a28189](https://github.com/BlenMiner/NowUI/commit/9a281894c47faf106a4cfb01bd4b6a42e50ac4e7))

# [1.4.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.3.0...nowui-v1.4.0) (2026-08-12)


### Features

* **sdf:** finish Arc and Pie primitives ([028695f](https://github.com/BlenMiner/NowUI/commit/028695fd063fefe09acff0890a2496f72b3e8e06))

# [1.3.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.2.0...nowui-v1.3.0) (2026-08-12)


### Features

* **deps:** make Unity integrations optional ([ed36f56](https://github.com/BlenMiner/NowUI/commit/ed36f56b3d964ab27a1ee79c2e5147e6b8e4b5dc))

# [1.2.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.1.2...nowui-v1.2.0) (2026-08-12)


### Features

* **sdf:** add custom shader hooks and optimize graph evaluation ([56f08b1](https://github.com/BlenMiner/NowUI/commit/56f08b16ea9fe4952d7a9bea704ba6035e0a3647))

## [1.1.2](https://github.com/BlenMiner/NowUI/compare/nowui-v1.1.1...nowui-v1.1.2) (2026-08-11)


### Bug Fixes

* honor canvas gamma vertex colors ([94c96cb](https://github.com/BlenMiner/NowUI/commit/94c96cbab08049dfea30e149396eb69d512a19f5))

## [1.1.1](https://github.com/BlenMiner/NowUI/compare/nowui-v1.1.0...nowui-v1.1.1) (2026-08-07)


### Performance Improvements

* optimize UI rendering hot paths ([b11874d](https://github.com/BlenMiner/NowUI/commit/b11874d3b10cd7f5abab5357a6d8e2acc617b8bf))

# [1.1.0](https://github.com/BlenMiner/NowUI/compare/nowui-v1.0.7...nowui-v1.1.0) (2026-08-06)


### Features

* add soft and SDF mask support ([455198f](https://github.com/BlenMiner/NowUI/commit/455198f1d69a98c48f0fe71b245b15a4f07898ff))

## [1.0.7](https://github.com/BlenMiner/NowUI/compare/nowui-v1.0.6...nowui-v1.0.7) (2026-07-31)


### Bug Fixes

* blur text fields on submit ([f17b992](https://github.com/BlenMiner/NowUI/commit/f17b992a6c610a6c8f400589a4ee40bd4352eca9))
* expose seamless polyline rendering ([9b08e8a](https://github.com/BlenMiner/NowUI/commit/9b08e8a8159233a82a311e03d704542f6e598114))
* stabilize editor GUI input routing ([65acb3b](https://github.com/BlenMiner/NowUI/commit/65acb3b65805a640f2100ae1f49243e5ad9aec0a))

## [1.0.6](https://github.com/BlenMiner/NowUI/compare/nowui-v1.0.5...nowui-v1.0.6) (2026-07-31)


### Bug Fixes

* stabilize editor GUI input and repainting ([95b3a5c](https://github.com/BlenMiner/NowUI/commit/95b3a5c88dcab9c62f9cb7d524efbe66f2cf327e))

## [1.0.5](https://github.com/BlenMiner/NowUI/compare/nowui-v1.0.4...nowui-v1.0.5) (2026-07-30)


### Bug Fixes

* editor IMGUI input handling ([83f558a](https://github.com/BlenMiner/NowUI/commit/83f558a2cf5b25006c1724e328fe18a3b2e4410c))

## [1.0.4](https://github.com/BlenMiner/NowUI/compare/nowui-v1.0.3...nowui-v1.0.4) (2026-07-30)


### Bug Fixes

* render speed ([d30c903](https://github.com/BlenMiner/NowUI/commit/d30c9034e788ad4625e23a1868f15961e0a95cdf))

## [1.0.3](https://github.com/BlenMiner/NowUI/compare/nowui-v1.0.2...nowui-v1.0.3) (2026-07-30)


### Bug Fixes

* editor gui shit ([ddd50c6](https://github.com/BlenMiner/NowUI/commit/ddd50c699cf7fef113f5644bf96047b83e09bedd))

## [1.0.2](https://github.com/BlenMiner/NowUI/compare/nowui-v1.0.1...nowui-v1.0.2) (2026-07-27)


### Bug Fixes

* focus ([4c8f929](https://github.com/BlenMiner/NowUI/commit/4c8f92990ae2a4931b6e730a1d82a65d6ed753f6))

## [1.0.1](https://github.com/BlenMiner/NowUI/compare/nowui-v1.0.0...nowui-v1.0.1) (2026-07-27)


### Bug Fixes

* focus with UGUI ([305af5a](https://github.com/BlenMiner/NowUI/commit/305af5a5533c0b524329c196d25def1b0a725d38))

# 1.0.0 (2026-07-26)


### Bug Fixes

* allow auto layouting for world graphics too ([55fb57d](https://github.com/BlenMiner/NowUI/commit/55fb57dd71e90894529bf27e7d81fad179dc3bb7))
* clicks no longer pass through occluding UGUI ([03cf213](https://github.com/BlenMiner/NowUI/commit/03cf213c9f4b7500a7b7bc2f2262689b0ac6a479))
* code editor corner rendering + add scrollbars ([784ada5](https://github.com/BlenMiner/NowUI/commit/784ada5ac979c20e573ab69f49cf19aee8279486))
* context menus are modal — block beneath, scroll dismisses ([4e70cf5](https://github.com/BlenMiner/NowUI/commit/4e70cf5c425f5d3b4894ffa9c9f50face99a4cb2))
* disable harfbuzz default features for WebGL lane ([9c7fe06](https://github.com/BlenMiner/NowUI/commit/9c7fe060b8d8111face538816d2f49ac865260aa))
* duplicate-label id collisions + Begin() content clipping/convergence ([e38d725](https://github.com/BlenMiner/NowUI/commit/e38d725830c50f41096fab1ca423899de2e1c83f))
* embed HarfBuzz via amalgamated build instead of vcpkg ([fc87bdd](https://github.com/BlenMiner/NowUI/commit/fc87bdda6f772350b875adda5dc02e2175456f6b))
* focus issues with navigation ([9b4bbac](https://github.com/BlenMiner/NowUI/commit/9b4bbace5b8193af55a3ab88cf85d610b7f0a18b))
* improve performance ([6ea5adb](https://github.com/BlenMiner/NowUI/commit/6ea5adb2931e668579ed07285b809c125e0a33c9))
* improve projection matrix width and height checks ([4ec0b54](https://github.com/BlenMiner/NowUI/commit/4ec0b541a3eff2565f7a3e64ac8e47a71fc63070))
* measure-pass id collisions + docs browser readability ([28d4911](https://github.com/BlenMiner/NowUI/commit/28d4911f5478612a55053544266760312d1c0354))
* mobile feature, worflow packing and optimisations ([fdbadaa](https://github.com/BlenMiner/NowUI/commit/fdbadaa44c64f902ed4b817e348b5541d77fb067))
* null reference in ToProjectFullPath method ([b0bc502](https://github.com/BlenMiner/NowUI/commit/b0bc5021664baaeda9e17ef0ec5948a9b198dd7d))
* remove visibility for internal methods to avoid confusion ([0420117](https://github.com/BlenMiner/NowUI/commit/0420117e004a8b29b0888743f524c458d44c25e9))
* replace mapfile with bash 3.2 compatible read loop in iOS packaging ([f67a00b](https://github.com/BlenMiner/NowUI/commit/f67a00b06dbc6756870ed99bd19f6767e0559e30))
* split lottie into multiple submeshes if it demands for it ([7397d44](https://github.com/BlenMiner/NowUI/commit/7397d4432461aa87a2fcc9b4b9dbaa6e25cda67e))
* text-erasing mask defaults, missing bold fallback, outline rendering ([3593df1](https://github.com/BlenMiner/NowUI/commit/3593df17275b5a36fb076a6d8ea13955e4b841cc))
* Tools/NowUI ([1574bf9](https://github.com/BlenMiner/NowUI/commit/1574bf951739a10b19e076736404d3a2bc4277d1))


### Features

* add cross-axis alignment for group children with SetAlignItems ([75fa0ee](https://github.com/BlenMiner/NowUI/commit/75fa0ee513ede1395b94bf27f2aad6359f268733))
* add line shortcuts and key repeat functionality in code editor ([93d3eb6](https://github.com/BlenMiner/NowUI/commit/93d3eb63466147691d4f383f5e14374aec5ec18f))
* add RenderTexture example and documentation for NowUI ([7381987](https://github.com/BlenMiner/NowUI/commit/7381987a8b6943d2363864e5c6130f4aea0f0723))
* AI helper ([43c53cd](https://github.com/BlenMiner/NowUI/commit/43c53cd5fa2e095a54957da9b9eb4e67bd00a6eb))
* Begin() content scopes on Checkbox and Radio, unified scope type ([8755f2d](https://github.com/BlenMiner/NowUI/commit/8755f2d0b76576b4bfac5ad21a19ebe6d1815260))
* browser-style text selection (core) + selectable markdown code blocks ([ab6f26c](https://github.com/BlenMiner/NowUI/commit/ab6f26c71f5bb218c22bafb7e0cf9d676a90e4a7))
* bundled Roslyn analyzer for provable builder/scope misuse ([a9541a3](https://github.com/BlenMiner/NowUI/commit/a9541a3b4977a5c7c71f5daad9780a03c627f16c))
* Burst-compiled managed Lottie tessellator ([cd30836](https://github.com/BlenMiner/NowUI/commit/cd3083671537f5e9ce29b748bbbb6b4955b46a2e))
* code editor extension (JSON + markdown profiles) ([cfa2ff8](https://github.com/BlenMiner/NowUI/commit/cfa2ff8777babb81e14a6ef65e1d720af65521a7))
* context menus (core) + selectable markdown paragraphs ([c9062cc](https://github.com/BlenMiner/NowUI/commit/c9062ccde3d429e58a7a157bdf0fd55e85830141))
* control interaction fixes, UGUI LayoutGroup sizing, comment cleanup ([8c35c1b](https://github.com/BlenMiner/NowUI/commit/8c35c1b1265fc90dff1ef7b2e9a6ad116b469063))
* controls foundation + Button, Checkbox, Radio, Slider ([7a09659](https://github.com/BlenMiner/NowUI/commit/7a096590993a6b7a70bdc50babbec71691fca182))
* controls phases 2-3 - ScrollView, TextField, Dropdown, overlays ([f7b80c8](https://github.com/BlenMiner/NowUI/commit/f7b80c87189020d07844cd1ba98fe4e81e82021e))
* docs browser Lottie demo page + stable sidebar sizing ([5543c22](https://github.com/BlenMiner/NowUI/commit/5543c22f5b8d6dc2424007a5ec6cf40e8b3e04ce))
* document-wide selection + fix stale overlay block after menu close ([1064fb7](https://github.com/BlenMiner/NowUI/commit/1064fb79f18632b56ddbbd5dd85da31e0094bf61))
* EventSystem focus interop + typed theme tokens ([e2ec111](https://github.com/BlenMiner/NowUI/commit/e2ec1115f001454ccc2728c3253271f594eadd6b))
* GitHub-flavored Markdown extension (NowUI.Extensions.Markdown) ([338ab18](https://github.com/BlenMiner/NowUI/commit/338ab18154273d82d93212cf241e43a362928606))
* gradients ([4dd32ab](https://github.com/BlenMiner/NowUI/commit/4dd32abf773e4d3060d6d7cd77bc24adaa9de22a))
* HarfBuzz shaping API in nowui-msdf native plugin ([64a292c](https://github.com/BlenMiner/NowUI/commit/64a292c1873a9cd760350f91dc6c87baf8472a75))
* HarfBuzz text shaping pipeline ([e9275e6](https://github.com/BlenMiner/NowUI/commit/e9275e6db4a7fa7343c5f17cd0f0e3b1eb4a0017))
* IME composition + triple-click line selection ([5beead8](https://github.com/BlenMiner/NowUI/commit/5beead89f7e277dfee3adb99d23a0cecdda37f25))
* implement automatic control identity using caller info for unique control instances ([77103e9](https://github.com/BlenMiner/NowUI/commit/77103e925ae3633806b61fbd07ad887c1a1b517b))
* introduce font stack ([8cf7345](https://github.com/BlenMiner/NowUI/commit/8cf7345112fd77491ece81f64f7b0e206a8b1e62))
* layout + text measurements fixes ([de0775f](https://github.com/BlenMiner/NowUI/commit/de0775f5a408c4982696d5d49805ec4580caa5d0))
* Lottie integration with native renderer (CPU) ([1dd6950](https://github.com/BlenMiner/NowUI/commit/1dd69504a53a251fd7aa8462cec379b11e87c1b3))
* managed font compiler fallback with Burst SDF baking ([fd30e6e](https://github.com/BlenMiner/NowUI/commit/fd30e6e7612696310332660ea6e613490d2b297e))
* managed-first font compiler + shaping bindings and by-index baking ([fe8b6e1](https://github.com/BlenMiner/NowUI/commit/fe8b6e144800ca0b8ea0485cf80e37863747e9fa))
* markdown copy button, clickable/local images, unified link spans ([b71e174](https://github.com/BlenMiner/NowUI/commit/b71e17483271fa4da17b6749bf18410f4ff73962))
* markdown syntax highlighting, images, and textured rectangles ([0bb9d49](https://github.com/BlenMiner/NowUI/commit/0bb9d495fd56a9110a29b7816336efe1b62020a0))
* multi-line text editing (NowTextArea) ([11ed1f1](https://github.com/BlenMiner/NowUI/commit/11ed1f17372e346760c1274d013559f89f63435a))
* NowLayout.Lottie ([b124524](https://github.com/BlenMiner/NowUI/commit/b124524849707ba9129f54fb48544d3ec0690262))
* shapes + refactoring ([ebcf1dc](https://github.com/BlenMiner/NowUI/commit/ebcf1dc7f4f5bc33282b18c21643c9283d6eb61f))
* side-by-side native vs managed font compiler example ([6ba76c1](https://github.com/BlenMiner/NowUI/commit/6ba76c153f71abc3cae807718b2469debe061092))
* sprite/9-slice rendering and extension-author DX round ([12f5f41](https://github.com/BlenMiner/NowUI/commit/12f5f411fcddd87404db03db8b02823accf7eacb))
* UGUI elements occlude NowUI pointer input ([298e63c](https://github.com/BlenMiner/NowUI/commit/298e63c9f5e39b9a795c2afca7024b6a506bbeb0))
* UIToolkit support and reduce native binary size ([a7a5f69](https://github.com/BlenMiner/NowUI/commit/a7a5f69d652dfedebb65133f7a02de5b14ac7e87))
* versioning ([600446e](https://github.com/BlenMiner/NowUI/commit/600446ecabe8f893a326459cc13bf95f6f3b7789))
* view stack ; fixes ([bc45a83](https://github.com/BlenMiner/NowUI/commit/bc45a83ad85a17cd02e6ecc424ca552931717062))
* world graphics ([aa51e84](https://github.com/BlenMiner/NowUI/commit/aa51e84d129aa482e2d5d4d63481642a8842534e))

# Changelog

All notable changes to the NowUI package are documented here. The format is
based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

### Added

- **Composite UGUI navigation for `NowGraphic`.**
  Add `NowUGUINavigationProxy` beside a graphic to keep editor-owned keys and
  internal focus moves inside NowUI, then yield to explicitly linked UGUI
  Selectables only at a real boundary. Directional re-entry seeds the matching
  edge, Tab supports separate previous/next exits, multiple retained graphics
  keep independent focus registries, and `NowGraphic.hasFocusedControl`
  exposes host ownership.

- **CSS-inspired gradient paints are a standalone primitive.**
  `Now.Gradient(rect)` draws one-quad linear, circular/elliptical radial, and
  conic gradients with named directions or CSS-style angles, clamp/repeat/
  mirror spread, repetitions, tint, masks, rounded corners, blur, and solid
  outlines. Ramps accept two colors or every color/alpha key from a Unity
  `Gradient`; a shared ramp atlas keeps different gradients on one material
  and steady-state drawing allocation-free after warmup. Mutable Unity ramps
  support caller revisions and `Now.InvalidateGradient(...)`, while
  `GradientField` invalidates automatically after edits. The dedicated builder,
  shaders, and batch kind leave `NowRectangle` and its solid path unchanged.

- **SDF scenes accept compatible custom material templates.**
  `NowSdfBuilder.SetMaterial(Material[, bool])` selects a compiled HLSL shader
  implementing material ABI v1, declared through `_NowSdfAbiVersion` and the
  public `NowSdf.MaterialAbiVersion` / `MaterialAbiProperty` constants. Scene
  caches retain separate direct and mask clones per template without mutating
  caller-owned materials, so queued direct SDF batches remain valid across
  template switches. Static snapshots retain upload and mask reuse; explicit
  per-frame synchronization recopies project properties and rerasterizes custom
  masks. A versioned shared shader include exposes an optional final-shading
  callback while preserving SDF evaluation, effects, UGUI clipping, ambient
  masks, and mask capture. Aurora, topographic-field, and paper-cutout shaders
  plus a live docs gallery demonstrate animated fills, custom contours, bevels,
  and a displaced distance-field shadow.

### Changed

- **SDF graph layers use packed contiguous shape ranges on the GPU.** Each
  distinct graph is uploaded once, repeated references reuse its range, and a
  layer or morph endpoint iterates only that graph's shapes instead of scanning
  every scene shape. The range reuses existing layer-vector components rather
  than adding another uniform array. Releasing an SDF cache now also evicts
  UGUI and world-host material clones derived from its owned source material.

- **Package guidance is now version-matched and agent-ready.** Public guides
  ship under `Documentation~` with a package `README.md`, a concise
  `AGENTS.md`, and an AI task router. The package also includes an opt-in
  `nowui` coding-agent skill plus Unity menu actions to install it into the
  current project's `.agents/skills` directory or copy a project-level
  `AGENTS.md` snippet. Cached package contents remain read-only and no setup
  runs automatically on import.
- **Layout now has an intent-first API and explicit host contract (breaking).**
  Prefer fluent `NowLayout.Row()` / `Column()` declarations with `Gap`,
  `Padding`, `Grow`, `AlignChildren`, `Justify`, and `Begin`; `Spacer` is the
  layout-DSL name for flexible space. `NowLayout.Rect` is renamed to
  `ReserveRect`, which makes its advancing side effect visible, and the old
  callback `Area` overloads are renamed to `RunMeasured`. Base
  `NowGraphic`/`NowWorldGraphic`/`NowPipelineGraphic`/`NowVisualElement` hosts
  are one-pass for explicit-rect UI. Their `NowLayoutGraphic`,
  `NowWorldLayoutGraphic`, `NowPipelineLayoutGraphic`, and
  `NowLayoutVisualElement` counterparts own an exact same-rebuild measure/draw
  cycle; code in those hosts uses ordinary scopes and must not add its own
  `RunMeasured`. `RunMeasured` remains the explicit bridge for manual hosts.
  The old pipeline/UI Toolkit measurement toggles are removed; the host type
  is now the single source of truth for one-pass versus exact layout behavior.
  Retained hosts now isolate string and integer control IDs per instance and
  expose `ResolveControlId(string/int)` for external focus/cache integration.
  Raw integer `Area` and `TryGetCachedAreaContentSize` ids are host/id-scope
  local too; pass `NowId.Resolved(...)` for an already-composed cache key.
  Alignment intent now makes otherwise-unsized nested containers fit their
  content, so centering a child row no longer silently stretches it edge to
  edge; use `FillWidth` / `FillHeight` when stretching is intended.
  Min/max-constrained `Grow` and main-axis stretch shares now redistribute
  remaining space across unconstrained siblings, and `Justify` positions any
  space left when every flexible child reaches its maximum.
- **Text fields support local appearance and layout sizing.** Both
  `Now.TextField(rect, ...)` and `NowLayout.TextField(...)` can configure
  radius, fill, border/focus/text/placeholder colors, padding,
  normal/focused outline widths, and elevation per instance. Layout fields also expose fixed/min/max,
  stretching, and alignment methods, so a search field no longer needs a
  custom renderer or global theme mutation. `Draw` now returns a
  `NowTextFieldResult` with the resolved `rect`, `changed`, and `submitted`
  state. Its implicit boolean conversion maps only to `changed`, preserving
  existing `if (Draw(...))` behavior, while layout callers can place
  adornments without a separate `ReserveRect` and can react to Enter/Return or
  the touch keyboard's Done action even when the value itself did not change.
  Passive measure passes never report submission.
- **Explicit rect slicing is safe to use sequentially.** `NowRect.TakeTop`,
  `TakeBottom`, `TakeLeft`, and `TakeRight` now snapshot their returned slice
  before assigning the remainder. The natural
  `var row = remaining.TakeTop(height, out remaining)` form therefore returns
  the requested row instead of observing the aliased remainder, while all
  slices remain clamped to non-negative extents.
- **The landing-page examples are responsive and interactive.** The explicit
  and `NowLayout` versions share presentation-only helpers, use symmetric
  centering, degrade through compact and very-short viewports, and wire search
  submission, both actions, and link-like controls to visible state. Desktop
  and compact variants are required by name in visual CI and use stricter
  golden-image tolerances.
- **Scope ownership is now explicit and fail-fast (breaking).** `StartUI`,
  draw-list, font, mask, transform, theme, control-id, input, layout, and label-style
  scopes share token-backed ownership: disposing a copied or callback-reentrant
  handle cannot close a newer scope, re-pool live state, or repeat teardown, and
  disposing a live outer scope before its inner scope throws without corrupting
  ambient state. `Now.StartUI` rejects same-frame nesting and starting inside a
  live retained-host, `NowGUI`, input, layout, theme, id, or draw-list scope,
  while abandoned prior-frame state (including nested captures and deferred
  overlays) is reported, unwound, and recovered.
  Retained hosts also reject synchronous recursive rebuilds with a clear error;
  nested content should be drawn compositionally or rebuilt by Unity as a
  separate retained surface.
  Layout areas/groups are using-only; `EndArea`, `EndHorizontal`, and
  `EndVertical` are no longer public.
- **Layout configuration no longer has hidden state (breaking).** The values on
  `NowLayoutOptions` are read-only; configure them through the fluent `Set...`
  methods so the corresponding option is always enabled. Invalid non-finite or
  negative sizes, non-positive stretch weights, contradictory min/max bounds,
  and unknown alignment values now throw at the call site. Fixed-size and
  stretch setters are mutually exclusive; a contradictory chain now throws
  instead of silently letting the last call win. A fixed main-axis size and
  `Grow` are rejected for the same reason. Root areas over an explicit rect
  reject placement-only options such as `Width`, `Grow`, and alignment instead
  of silently ignoring them.
- **Dead or misleading APIs were removed (breaking).** The process-wide
  `NowLayout.labelStyle` setter and `ClearLabelStyle` are internal; use
  `NowLayout.OverrideLabelStyle(...)` for a bounded override. `NowText.padding`,
  `NowText.SetPadding`, and the unused text-preset padding constructor argument
  were removed because no text renderer consumed them; inset the target rect
  instead. `NowSplitView.Begin` now returns the non-disposable
  `NowSplitViewResult`; dispose only the pane scopes returned by `BeginFirst`
  and `BeginSecond`. `NowGUIScope.isRepaint` was removed: branching on it
  skipped the non-Repaint IMGUI passes where pointer and keyboard input is
  intentionally processed; drawing is already suppressed automatically.
- **Input scopes are transactional.** Provider failures during `Begin` or
  measurement restore the complete previous context, nested scopes restore
  their provider, and overlay-flush failures still unwind scope state.
- **Draw-list capture is exception-safe.** Overlay or mesh-upload failures now
  cancel the active capture, clear partial target geometry, roll back only the
  deferred overlays and pointer blocks queued by that capture, and leave both
  pre-existing overlay state and the next capture usable.
- **The local test harness fails closed.** It resolves the repository and Unity
  version independently of the caller's working directory, discovers matching
  Unity Hub installs, rejects invalid editor overrides, and treats malformed,
  failed, or empty NUnit result files as failures. Generated result XML is no
  longer tracked. Its `landing-page-now` and `landing-page-now-layout` captures
  instantiate the public example components through their real UGUI hosts and
  are covered by golden-image comparison.
- **DX hardening pass (breaking).** String and integer `NowId`s now resolve
  within the active host/`NowControls.IdScope` for controls, layout groups,
  caches, navigation, and input cross-references. Reusable surfaces therefore
  cannot silently share state just because both use `.SetId(1)`. Use
  `NowId.Resolved(value)` only when `value` already includes its complete scope
  ancestry (for example, a host `ResolveControlId(...)` result or a child id
  made with `NowInput.CombineId`). `Now.screenMask` is now a read-only
  property (start a sub-region frame via `Now.StartUI(rect, uiScale)`
  instead). `Now.Text(rect)` honors the ambient `Now.Font(...)` scope as its
  docs promised. `SetPosition` on `NowRectangle`/`NowText`/`NowGlass`/
  `NowLottie` moves the constructor-defaulted mask with the rect, so moved
  templates no longer clip to their original bounds (masks pinned with
  `SetMask` are untouched). `NowRectangle.SetPadding` stores the caller's
  values and applies them at draw time -- order-independent with
  `SetPosition`/`SetMask`, same visuals, and the public field now holds the
  positive padding that was set.
- **Frame lifecycle self-heals leaked scopes.** `Now.StartUI` resets leaked
  draw-suppression scopes (which used to blank all rendering app-wide), theme
  scopes, id scopes, and passive input scopes from prior frames, logging an
  attributable error/warning once instead of failing silently. Nested
  `StartUI` calls and invalid screen masks are reported instead of silently
  discarding the frame, and missing bundled resources (UIMaterial, NotoSans,
  glass materials) log a one-shot error instead of rendering nothing.
- Package dependencies on Burst, Collections, and Mathematics are now declared
  explicitly in `package.json`, so a Git/UPM install resolves the managed font
  fallback and supporting collections APIs without relying on packages that
  happen to be present in the host project. Versions align with Unity 6000.4's
  supported packages, and the UnityWebRequest texture module used by Markdown
  image loading is now declared as well.

- **Date and time picker navigation.** The calendar header label is now
  clickable and zooms out to a month grid and then a 12-year grid (arrows step
  month/year/12 years per view, Escape steps one zoom level back, arrow keys
  move and submit selects). The time picker popup replaces its spinner fields
  with an Android-style clock dial: clickable hour/minute header segments,
  tap-or-drag selection with hour→minute auto-advance, a dual ring in 24-hour
  mode (outer 1–12, inner 13–00), AM/PM chips in 12-hour mode, dial snapping
  via `SetMinuteStep`, and arrow-key editing. Custom renderers can theme the
  dial through `NowControlRenderer.CalculateClockDialMetrics`/`DrawClockDial`
  and the new `clockDialSize`/`clockHeaderHeight` style values.

- **Project-wide DX/UX/performance pass.** Text editing follows platform
  conventions: shift-click extends the selection, text fields and areas gain
  undo/redo, Escape reverts a text field to its focus-time value while Enter
  commits, placeholders stay visible while an empty field is focused, AltGr
  characters are no longer swallowed on Windows/Linux layouts, and macOS uses
  Option/Cmd word- and line-navigation (Ctrl on Windows/Linux, as before).
  Popups behave like macOS menus: the press that dismisses a dropdown-family
  popup is consumed instead of activating the control beneath, Esc closes
  exactly one layer when popups nest, dropdowns are fully keyboard-navigable
  (arrows, Return, type-to-select), date pickers support arrow-key day
  navigation, popups clamp to short views and scroll, the combo box filter
  stays typable while its popup is open, and a key-binding capture cancelled
  with Esc no longer also closes the enclosing popup. Time picker edits
  preserve seconds; split-view dividers keep the grab offset. Steady-state
  per-frame allocations were removed across the runtime (multi-line text
  segmentation, numeric field formatting, gradient/curve fields, markdown
  with styles, rich text layout/hit-testing, markup rendering, docking ids,
  glass batch keys), scroll input is normalized across UI Toolkit/IMGUI
  hosts, the drag threshold scales with DPI on touch devices, and
  `NowInput.navigationKeys` can disable WASD/space/tab/enter UI navigation
  for games that need those keys. Scroll views expose `scrollOffset` /
  `ScrollToEnd()`; `NowChip.Draw` now reports removal only via its out
  parameter; effect contexts take caller-passed time via `SetTime` (no hidden
  clock); `NowCornerRadius.FromPacked` round-trips correctly.

- **Full visual redesign of the default theme.** New slate-neutral light and
  dark palettes (WCAG-contrast checked), a typographic scale
  (`Display`/`Heading`/`Subheading`/`BodyStrong`/`Label`/`Caption` join the
  existing text styles, with per-preset font weight), retuned spacing/radius
  scales, and a two-layer elevation shadow system
  (`NowElevationToken.Raised/Overlay/Modal`). The default control renderer
  absorbs the former HeroUI polish: soft shadows, line-drawn chevrons and
  check marks, offset focus rings, pressed scale, and token-driven
  hover/pressed states that stay visible on dark surfaces.
- `NowColorToken` grows from 8 to 27 roles: surface/accent state variants,
  `SurfaceElevated`, `BorderStrong`, `FocusRing`, `Success`/`Warning`/`Danger`
  triads, `Shadow` and `Scrim`. Themes authored against the old 8 colors keep
  working — missing roles derive automatically on load, and
  `NowThemeAsset.MigrateDerivedRoles()`/`RegenerateDerivedRoles()` bake them.
  Color lookups now hit a flat cache instead of a switch.
- `NowRectangleStyle` gains `Elevated`, `AccentSoft`, `Danger`, `Ghost`.
- Built-in themes are now `Default`/`DefaultDark` and
  `Material`/`MaterialDark`, cross-linked as light/dark counterparts;
  `NowTheme.preferDark = systemDarkMode` switches the whole UI. The theme
  generator writes the full extended role set.
- Wheel scrolling a text area now works over its padding, not just the inner
  text rect.
- Glass backdrop render-texture and derived-material lifecycles are shared
  between the UGUI replay path and the world camera-backdrop path
  (`NowGlassBackdropSurface`), so the RT descriptor and play/edit destroy
  handling cannot drift apart. The capture pipelines stay per-host.

- Input internals reorganized into `Runtime/Input/`: providers
  (`NowScreenInputProvider`, `NowIMGUIInputProvider`,
  `NowRectTransformInputProvider`, `NowWorldInputProvider`,
  `NowUIToolkitInputProvider`) are now standalone files instead of being
  embedded in `NowInput.cs`/`NowWorldGraphic.cs`/`NowVisualElement.cs`.
  Namespaces and type names are unchanged.
- `NowGraphic` and `NowWorldGraphic` share one interaction-repaint watcher
  (`NowInteractionRepaintTracker`) instead of duplicating input-change
  tracking per host.
- UGUI raycast-gate queries are cached per frame and pointer position: many
  NowUI hosts in a scene now cost one `EventSystem.RaycastAll` per frame
  instead of one per host.
- Directional focus navigation keeps a sticky cross-axis anchor: repeated
  moves hold the row/column you started in even when an offset control (a
  lone centered button between two rows) sits in between, matching
  console/TV navigation conventions. The anchor follows deliberate moves on
  its own axis, translates with scrolled content, and resets on any pointer,
  `Focus()`, Tab, or explicit-link focus change. Directional focus seeding
  (pressing a direction with nothing focused) now prefers controls visible
  in the viewport over ones scrolled out of it.

### Fixed

- Editor IMGUI panels now use their native control identity for pointer
  capture. Drags keep receiving routed events outside the panel, and lost
  capture cancels the active interaction without synthesizing a click or
  leaving a scrollbar latched. Cached panels are isolated by owning
  `EditorWindow` plus native control ID (with a GUI-context fallback for
  non-window hosts), so docked HostView reuse and equal control numbers cannot
  share rendering, input, control state, or the per-panel focus/Tab registry.
  Losing application/window focus also clears panel focus and resets held
  pointer, navigation, submit, and cancel latches.

- Modal popups now own wheel input before their deferred content draws and
  contain unhandled wheel ticks at their own scroll limits, so an enclosing
  NowUI or native IMGUI scroll view does not move behind them. Ordinary nested
  scroll views retain edge fall-through.

- IMGUI one-shot state now uses a monotonic input-pass token rather than
  `Time.frameCount` as event identity. Raw key capture, text/shortcut claims,
  cancel claims, focus traversal, and popup/pointer registration remain
  distinct and bounded when Unity dispatches several events in one frame.
  Claimed native KeyDown and handled pointer events are consumed at their
  owning panel so sibling IMGUI controls cannot replay them.

- Static open popups now converge to idle instead of perpetually repainting
  editor RenderTextures. Immediate and deadline requests target the owning
  `EditorWindow`; carets schedule only their next blink-phase boundary rather
  than continuously repainting, including in UI Toolkit hosts whose 16 ms loop
  now stays paused unless continuous rebuilding is requested. Temporal repaint
  demand no longer marks `GUI.changed`.

- Live idle EditorWindows retain their cached panel state, while a resumed,
  continuously active window reclaims obsolete sibling panel IDs after a grace
  interval and disposes their renderer, RenderTexture, focus/input state, and
  repaint deadline. Closing a window still releases its remaining cache
  immediately.

- Drag and middle-button auto-scroll now request the final repaint that reaches
  a scroll clamp, then stop rebuilding while motion only pushes against that
  edge.

- Failed deferred overlay passes now roll back their provisional pointer
  blocks while preserving the same owner's last completed footprint. A
  throwing popup callback therefore cannot leave either a new invisible hit
  region or a transient hole in the prior valid one.

- Editor IMGUI now processes Tab and Shift+Tab during the native key pass
  instead of waiting for `Time.frameCount` to advance. The consumed key
  requests a repaint, and repeated Layout/Repaint passes update a bounded
  per-panel focus registry rather than accumulating duplicate entries.

- Editor IMGUI keyboard passes now refresh same-frame text-input samples and
  consume claimed KeyDown events once. Enter therefore reliably submits and
  blurs a single-line `TextField` without leaking the held key to a later
  control; multiline text areas and code editors keep their existing behavior.

- Composite UGUI navigation now defers directional and Tab routing until a
  dirty retained host has committed its current focus registry, so a newly
  enabled final control is selected instead of being skipped. UGUI handoff is
  queued outside Canvas rebuilds, direct proxy-to-proxy selection seeds the
  destination, and directional return restores the yielding internal control
  when it remains focusable.

- Text editing now has durable focus-input ownership across retained UGUI idle
  frames: TextField and TextArea consume W/A/S/D, arrows, d-pad/stick navigation
  without losing focus while still allowing Tab traversal, and CodeEditor owns
  Tab as well. Cancel reaches the focused editor before the global focus fallback
  (with IME composition retaining first claim on Escape). RectTransform input
  providers also preserve keyboard/gamepad-only snapshots when no usable pointer
  is present, so navigation, submit, and cancel reliably wake `NowGraphic` hosts.

- Retained UGUI and world-space hosts now repaint for text editing keys and
  keyboard shortcuts as well as pointer/navigation changes. Combo-box typing,
  clipboard commands, undo/redo, and other keyboard-only interactions no
  longer wait for an unrelated pointer event when continuous rebuilding is
  disabled.

- Scroll views no longer flash a phantom horizontal scrollbar (with a
  one-frame content rewrap) on the frame content first grows past the
  viewport height. Bar visibility now also requires the content to exceed
  the extent it was actually measured against, so stretch-width content
  that merely filled last frame's full width cannot read as horizontal
  overflow once the vertical bar reserves its gutter. Genuine overflow
  revealed by a width reduction shows one re-measure later (same-frame in
  measure-pass hosts), and a bar hides immediately when the viewport grows
  enough for content to fit. `NowScrollScope` exposes
  `verticalScrollbarVisible` / `horizontalScrollbarVisible`.
- Pipeline-rendered layout UI can use `NowPipelineLayoutGraphic` for an exact
  measure/draw cycle, so flexible space, stretching, and auto-sized groups are
  correct on their first frame. Measurement is decided per graphic in the
  shared camera build; an explicit-rect `NowPipelineGraphic` remains one-pass
  and does not inherit another graphic's layout cost.
- Text selection highlights no longer double-blend into darker vertical bands
  where styled runs meet (a link followed by punctuation, bold inside a
  sentence): highlights bridging into a same-row segment clip to that
  segment's start instead of overshooting past it, and contiguous same-row
  rects merge into a single quad before drawing. Segments also carry the
  font style they were laid out with (`NowTextSelectionLine.fontStyle`, set
  alongside the existing `fontSize` override), so bold headings highlight and
  hit-test with bold metrics instead of coming up short of the word.
- Clicking a context menu item over a text selection no longer clears the
  selection before the item can act on it. The menu retains the owner's
  focus while open (`NowFocus.RetainFocus`), and item clicks — which deliver
  one frame after the menu closes — now match by label instead of by
  position, so a "Copy" click can never fire the item that slid into its
  slot (previously it triggered "Select All" when the selection state
  changed between the click and delivery frames). A click whose item is not
  re-declared on the delivery frame is dropped instead of waiting to match a
  later layout.
- Per-corner radii now round the corners they name. `NowCornerRadius.packed`
  was vertically flipped against the shader's corner decode, so
  `NowCornerRadius.Top(...)` rounded the bottom corners (node title bars,
  file picker headers, and the context menu scroll strips all drew mirrored).
  Code that unpacked a packed radius `Vector4` by component must switch to
  the new order: `x`=topRight, `y`=bottomRight, `z`=topLeft, `w`=bottomLeft.
- Deferred overlay draws (context menus, dropdown popups, tooltips, dialogs)
  now capture the ambient theme scope at declare time and re-apply it when
  the overlay queue flushes. Previously popups rendered with whatever theme
  was active at end-of-frame — outside every `NowTheme.Scope`, so scoped
  themes never styled them.
- The built-in fallback light theme (used when no theme asset is scoped or
  assigned) is now fully initialized; it previously shipped blank style
  constants, leaving popups square-cornered and unpadded.
- Context menu scroll strips are drawn as the popup's own rounded shape
  clipped to the edge band, so they follow the menu's rounded silhouette
  exactly instead of overpainting the corners with a square rect (a plain
  strip rect cannot round correctly once the corner radius exceeds half the
  strip height).
- A context menu now belongs to the input surface that opened it: two
  surfaces sharing a menu id no longer both draw the menu (and the wrong one
  can no longer consume the item click).
- Context menus opened from inside another popup (the animation curve
  editor's tangent menu, dropdowns in dialogs) now win the pointer over the
  popup content beneath them: modal blocks apply between overlay layers, with
  only the modal's own overlay subtree exempt. Previously all overlay content
  bypassed pointer blocks, so the popup underneath kept claiming presses —
  menu items would highlight but clicks fell through (e.g. double-click added
  a curve key instead of picking a tangent option).
- Context menu submenus no longer snap shut when the pointer crosses a
  sibling row diagonally on its way into the submenu: switching away from an
  open submenu now waits for a short hover-intent delay (timed from the input
  snapshot, no hidden clock).
- World-space popups fitted to the camera view stay interactive beyond their
  surface rect: the ray-to-surface resolver and the world input provider now
  treat a surface's own overlays as part of its hit area.
- Overlay pointer blocks are scoped to the host that registered them. A
  context menu on one world nameplate no longer freezes every other NowUI
  surface (their local coordinates were being compared against foreign block
  rects); each surface is modal only to itself.
### Removed

- `NowControls.StateTint` (brightness-multiplier hover/press states —
  invisible on dark surfaces). Use `NowControls.StateColor` or the explicit
  `SurfaceHover`/`AccentHover`/`*Pressed` tokens.
- `NowHeroUIControlRenderer` and the `White`/`Dark`/`Night`/`HeroUI`/
  `HeroUIDark` theme assets: the HeroUI look is now the built-in default.
- Hard dependencies on the Input System, Unity UI, and UI Toolkit. NowUI
  detects each package when Unity resolves it, including transitively. The
  default input provider prefers an enabled Input System and falls back to an
  enabled legacy Input Manager for mouse, touch, keyboard, text, and IME.
  Existing projects that relied on NowUI to install an optional package must
  add that package to their own manifest. Without the Input System package,
  the key-binding APIs that expose `UnityEngine.InputSystem.Key` are omitted.

### Added

- **3D model previews compose as ordinary NowUI textures.**
  `NowModelPreview` owns a preview camera, stable responsive `RenderTexture`,
  automatic framing, fixed or draw-sized resolution, and
  `WhenDirty`/`EveryFrame`/`Manual` refresh modes. The default isolated source
  path submits static meshes and CPU-baked skinned snapshots directly without
  instantiating or mutating the caller's source. `FromSceneObject(...)` instead
  borrows a user-owned loaded hierarchy so Unity retains normal GPU skinning,
  LOD, particles, Animator, dressing, placement, and culling behavior.
  `Now.Model(rect, preview)` preserves masks, rounded corners, tint, outlines,
  custom materials, and effect scopes. Preview renders are deferred outside UI
  rebuilds, stop scheduling when clean or explicitly paused without mutating
  caller-owned simulation, reuse warmed draw-list and resource bookkeeping
  without GC, and use premultiplied-alpha sampling without dark silhouette
  fringes. A shared private Unity scene isolates raw-preview lighting and
  environment with no per-frame scene scan; loaded-scene lighting is an
  isolated-mode opt-in and URP/HDRP volume post-processing remains independent.
  Each preview retains only one hidden Camera GameObject; the disabled key
  light, SRP request, directional scratch state, and discovery buffers are
  shared across serialized preview work. Raw object matrices and bounds stay
  cached until their presentation transform or hierarchy changes.
  URP 17.3+ uses the native RenderGraph renderer-pass path, while earlier URP
  versions retain the compatibility execution path.
- **Live embeds in Markdown, including inline NowUI markup.** Fenced code
  blocks can now render as live content: pass a caller-owned
  `NowMarkdownEmbedSet` to `NowMarkdown.Document(text).SetEmbeds(...)` and
  fences whose info string matches a registered renderer draw live inside
  the document flow, height-converging like images. The new
  `NowUI.Extensions.Markdown.Markup` bridge assembly ships `NowMarkupEmbeds`,
  which renders ` ```markup ` / ` ```nowui ` fences as live NowUI markup with
  shared state and event queries (`Clicked`/`Changed`/`Action`); without an
  embed set every fence stays a highlighted code block, so documents degrade
  gracefully. `NowLayout.TryGetCachedAreaContentSize` is now public — the
  measured content extent of an explicit-id root area, named to avoid implying
  that a nested group's parent-scoped cache key can be queried globally.
- **DX pass additions.** `Now.StartUI(NowRect, float uiScale)` combines a
  sub-region surface with density scaling. `SetOutline(width, color)`
  overloads on `NowRectangle`, `NowCircle`, `NowTriangle`, `NowPolygon`, and
  `NowGlass` set the outline in one call (width-only outlines render nothing
  until a color is supplied, now documented). `NowLayout.OverrideLabelStyle`
  scopes a label-style override and `ClearLabelStyle` restores theme tracking.
  Rich text `<color>` accepts 3/4-digit hex and HTML color names, and
  `NowRichText.SetPlainText()` marks a value as deliberately unparsed (dev
  builds hint once when markup-looking tags render literally). The code
  editor registers a plain-text language ("text"/"plain") and falls back to
  it when given a null language; `NowMarkupFile` logs load failures once per
  distinct error in dev builds. Reversed slider bounds normalize instead of
  destroying the value, and the color picker no longer silently clamps a
  caller's HDR color while reporting no change.
- **Node graph authoring and embedded-control APIs.** Node definitions can
  describe search categories, details, keywords, content geometry, dynamic
  initialization, and ports that are added, updated, or removed by stable id.
  Nodes gain keyed string metadata that survives history and clipboard
  operations; graphs can clear/reset schema-backed state, prune invalid links,
  and preview link validity without mutating. Custom node bodies gain mixed-
  height/full-width row helpers, graph/screen coordinate conversion, and an
  undo-aware `RecordChange()`. Search now ranks metadata matches, supports a
  configurable result limit, and accepts generic Submit/Cancel input.
- **Richer combo boxes and selectable rows.** `NowComboBox.Draw(ref string)`
  stores option text directly and can accept a typed custom value. Popup rows
  support searchable secondary details and a minimum width independent of the
  closed field. `Now.SelectableRow` / `NowLayout.SelectableRow` add a focused,
  theme-aware list row with caller-owned selection.
- Public active-transform point/vector conversion helpers on `Now`, plus
  dock-space `SetPaneRadius` and `SetPaneOutline` styling controls.

- **Node graph UX pass.** Six interaction upgrades from a reference-editor
  audit (Blender, Blueprints, Figma, touch): (1) **drag a fresh wire onto
  empty canvas** opens the node search filtered to kinds with a compatible
  port and auto-wires the one you pick (`SetDropToSearch`, on by default);
  (2) **release-to-snap** — dropping a link near a compatible port connects
  to it without a pixel-perfect hit, and enlarged, nearest-center port
  targets (`style.portHitRadius`/`portSnapRadius`, `SetPortHitRadius`) make
  wiring workable on a fingertip; (3) **marquee add/subtract** — Shift adds,
  Ctrl/Cmd subtracts, and a modifier-click no longer wipes the selection;
  (4) **arrow-key nudge** of the selection (Shift = larger step, `SetNudge`),
  coalesced to one undo per hold; (5) **reachable pan** — right-drag pans
  (a right *click* still opens the menu) and `SetPanWithPrimaryDrag(true)`
  makes a one-finger/primary drag pan on touch (marquee moves to Shift-drag);
  (6) **Backspace** deletes the selection alongside Delete (Mac keyboards).
  The audit's larger structural items — a multi-touch input substrate for
  pinch/two-finger pan, node groups/comment frames, resize handles,
  auto-layout, and full keyboard graph-building — are scoped as follow-ups.
- **Node graph evaluation.** `NowNodeGraphEvaluator<T>` computes values from a
  node graph: register a handler per node kind, pull upstream values with
  `ctx.Input(portId, fallback)`, and call `Evaluate`/`TryEvaluate` on any node
  or output port. Evaluation memoizes shared upstream nodes per call, treats
  unconnected ports and unregistered kinds as fallbacks, and breaks cycles
  deterministically so half-edited graphs stay evaluable.
  `NowNodeGraph.TryGetInputLink` exposes the underlying link lookup. The new
  `NowMathGraphExample` (`Assets/Scenes/MathGraph.unity`) dogfoods it as a math
  playground whose plot node samples and draws `f(x)` live while constants,
  links, and nodes are edited.
- **Node previews.** `NowNodeDefinition.Preview(renderer, height)` adds a
  preview area to a node kind: it grows the node below its body content, the
  preview renderer receives the shared content context with `isPreview` set,
  and node contexts expose `hasPreview`/`previewRect` for custom renderers.
  Minimizing a node (its title-bar compact toggle) hides the preview along
  with the body. The math graph example gives every producing node a live
  sparkline preview of its own `f(x)`.
- **Typed port colors and conversion-gradient links.** `NowNodeGraphSchema.
  TypeColor(typeId, color)` colors port dots and connections by value type
  (explicit `port.color` still wins). Links whose endpoint types differ — an
  allowed conversion — draw with a gradient from the output type's color to
  the input type's, and the pending link drag shows the same gradient over a
  compatible target. Powered by new core gradient strokes:
  `NowLine.SetGradient(from, to)` blends straight lines, polylines, and
  Beziers along their length on both the dedicated Bezier shader path and the
  flattened mesh path, with dashes sampling their slice of the gradient and
  arrow heads taking their endpoint color.
- **Node graph link re-plugging and clipboard.** Dragging from an occupied
  input port picks up the existing connection instead of starting a new one:
  drop it on another compatible input to rewire, drop it on empty canvas to
  unplug it, or drop it back on the same port for a history-free no-op.
  `NowNodeGraphClipboard` adds copy/cut/paste/duplicate for the node
  selection — links between copied nodes are captured and remapped to the
  fresh ids on paste, relative layout is preserved around the paste position,
  and everything is undoable. The canvas answers the standard
  Ctrl/Cmd+C/X/V/D shortcuts while focused (paste lands at the pointer), the
  context menu gains Copy/Cut/Paste/Duplicate items (paste lands at the
  click), and `SetClipboard` isolates an editor from the default shared
  buffer. The context menu's Undo/Redo items are now opt-in
  (`undoRedo = true`; the keyboard shortcuts are unaffected) and the delete
  item is labeled "Delete".
- **Node graph visual polish and editor shortcuts.** Nodes cast the theme's
  elevation shadows (selected nodes lift higher; `style.nodeShadows` opts
  out), `node.color` now tints the title bar instead of the whole body with
  the vertically centered title text picking a contrast-aware color, a
  hairline separates the title from the body, the default grid is much
  quieter, hovered nodes emphasize their border, connected ports draw filled
  while empty ports draw as hollow rings, and during a link drag
  incompatible ports dim while compatible ones grow.
- **Reroute nodes.** `schema.Reroute(kindId)` registers a tiny pass-through
  pill for tidying wires: no title bar or toggles, dragged by its body, one
  input and one fan-out output at its left/right center
  (`NowNodeGraphSchema.RerouteInputPortId`/`RerouteOutputPortId`), restylable
  via `DrawReroute` and flagged `reroute` in the node render context. Wire
  the evaluator with a one-line pass-through handler.
- **Node search palette.** Space over a focused canvas opens a
  VSCode-style palette at the pointer: a standard `NowTextField` query
  (caret, selection, clipboard, IME) filters the schema's node titles,
  Up/Down/Enter or click creates at the opening position, Escape or an
  outside click dismisses. Recently created kinds are offered first on an
  empty query, so repeating the last node is Space+Enter. The canvas result
  reports `searchOpened`.
- **Compact nodes.** Every node gets a minus/plus toggle in its title bar
  that collapses it to just the title and ports (wide nodes also narrow),
  hiding body content and preview, for dense graphs. `node.compact`
  serializes and round-trips history, the canvas result reports
  `compactToggled`, and custom renderers restyle the glyph via
  `DrawCompactToggle`. Connections are first-class:
  hovering thickens a wire, clicking selects it (`graph.selectedLink`,
  cleared by any node selection), Delete removes it undoably, and the
  selected wire brightens over a soft halo. Escape cancels a link drag or
  marquee, Ctrl/Cmd+A selects all nodes, and F frames the selection or whole
  graph. Renderer contexts expose the new `hovered`/`connected`/`selected`
  state for custom skins.
- **Browser-style scroll view auto-scrolling.** Drag-selecting text (or any
  custom drag gesture that calls `NowScrollView.RequestDragScroll()` on its
  dragging frames) auto-scrolls the innermost enclosing scroll view while the
  pointer sits near or past the viewport edge, speeding up with distance.
  Middle-click autoscroll pans like a browser: a middle press drops an anchor
  and the view scrolls with speed proportional to the pointer's distance from
  it — press-drag-release pans once, a middle click with no drag keeps
  panning until any button press or cancel ends it. The anchor visual routes
  through the new `NowControlRenderer.DrawScrollPanAnchor` hook so themes can
  restyle it.
- **HTML-inspired markup expansion and typo-safe lookups.** The markup
  extension gains `h1`–`h6`, `hr`, `ul`/`ol`/`li`, `details`/`summary`
  (foldout), `tabs`/`tab`, `switch`/`toggle`, `radio` with HTML-style `group`
  semantics, `progress` (state-bound, indeterminate when valueless, sweep
  clocked by a caller-updated `time` state key), `badge`, and `chip`;
  `strong`/`em`/`del` map to rich-text bold/italic/strikethrough and
  `<option selected>` seeds a dropdown's default row. Documents expose a
  parse-time `manifest` of declared ids, state keys, and `emit(...)` action
  names; result queries such as `Clicked("save")` warn once in the editor and
  development builds when the name is never declared (toggle with
  `NowMarkup.validateQueries`), and `Changed()` matches element ids or state
  keys. `NowMarkupBindings.GenerateSource` — or the **Assets → NowUI →
  Generate Markup Bindings** menu on a markup file — emits a constants class
  (`MainMarkup.Ids.Save`) so C# stops repeating hard-coded lookup strings.

- **Scrollable context menus.** Menus taller than the visible view clamp
  their height and scroll — mouse wheel, or OS-style top/bottom hover strips —
  so every option stays reachable instead of overflowing the viewport.
  Submenus clamp and scroll independently, anchor to their scrolled row, and
  close when their row scrolls out of view. Scrolling over an open menu
  scrolls it; scrolling elsewhere still closes it. World-space hosts clamp
  against the popup's screen-space projection, so tilted surfaces clamp
  correctly (`INowPopupFitProvider.ClampPopupRectToView`,
  `NowOverlay.ClampScreenToView`).
- Menu Lab pages for hands-on edge-case testing: a "Menus" tab in the control
  gallery example (60-item playground menu, 80-item submenu, deep nesting,
  screen-corner and 100-item menus) and a right-click stress menu on the
  world graphic example (40 overflow options, 50-item submenu, deep chain).

- **Central pointer-ownership arbitration** (`NowPointerArbiter`): every input
  surface (screen path, canvas graphics, world graphics, UI Toolkit hosts)
  registers a per-frame claim — layering tier, depth, whether it has content
  under the pointer, and held buttons — and exactly one surface owns the
  pointer, resolved one frame late so the result never depends on host update
  order. Ownership latches during drags. Surfaces that never claim (single-
  surface apps, custom providers, tests) keep today's behavior. This replaces
  the tick-order-dependent behavior that let clicks land on surfaces behind
  popups and menus.

- **A wave of new controls**, all following the standard dual
  `Now.*`/`NowLayout.*` factories, caller-owned values, theme tokens,
  focus/keyboard navigation, and zero steady-state allocations: `Switch`,
  `ProgressBar` (determinate + caller-timed indeterminate), `Badge`, `Chip`
  (selectable/removable), `NowTooltip.For(...)` (hover/long-press, passive
  overlay), numeric text field spinner buttons (`SetSpinner`),
  `TabBar`/`TabView`, `SplitView` (draggable focusable divider), `TreeView`
  (caller-owned expansion/selection state), `ComboBox` (searchable dropdown),
  `DatePicker` (calendar popup, range clamping, caller-passed today),
  `TimePicker` (12/24h), `Foldout` (collapsible section header, caller-owned
  or control-owned expansion), `MaskField`/`LayerMaskField` (multi-select
  bit-flag dropdown with Nothing/Everything rows; the LayerMask twin edits
  the project's named layers), `KeyBindingField` (click-to-capture key
  binder, with `NowKeyNames.GetName` exposing the display names), and
  `Inspector` (reflection-driven Unity-style property rows for any
  serializable type).
- `NowOverlay.DeferPassive` for overlays that draw on top without blocking the
  pointer.

- `NowDrawList.Warmup(...)` and `NowRenderer.Warmup(...)` to run a
  representative initialization frame and clear the result before measuring
  allocation-sensitive steady-state rendering.
- Input-aware `NowDrawList.Warmup(...)` / `NowRenderer.Warmup(...)` overloads
  and `NowControlState.Warmup<T>(id)` for prewarming interactive, known-id
  control state outside measured frames.
- Glass diagnostics now support caller-owned, allocation-free entry reads via
  `NowGlassSettings.TryGetLastFrameDiagnostic(...)`,
  `CopyLastFrameDiagnosticsTo(...)`, and
  `ReserveDiagnostics(maxPanesPerFrame)`.
- UPM `Samples~` quick-start sample and Unity test CI workflow for edit-mode
  and play-mode validation on a self-hosted Windows Unity runner.
- World-space rendering: `NowWorldGraphic` hosts NowUI directly on a
  `MeshFilter`/`MeshRenderer` for billboards, nameplates, hover tooltips and
  diegetic panels, with ray-mapped pointer input, per-instance control id
  scoping, configurable always-visible vs scene-occluded depth, and an
  optional `NowWorldDeformer` hook for curved or wrapped surfaces.
- SDF shape extension (`NowUI.Extensions.Sdf`, its own assembly): composable
  circles, boxes, rounded boxes, ellipses and capsules drawn as one
  material-backed quad, with union/subtract/intersect operations, smooth
  blends, reusable graph operands, distance-field morphs between graphs,
  per-shape colors, scene texture fills, explicit-rect and layout-flow builders,
  and UGUI capture support through the standard NowUI batcher.
- Runtime Lottie URL loading via `NowLayout.Lottie(url)`,
  `NowLottieCache`, `NowLottieAsset.LoadFromUrl(...)`,
  `SetSourceFromUrl(...)`, byte-based source assignment, and the
  `NowLottieGraphic` Animation Url field.
- Id-less `NowInput.Interact(...)` overload coverage now matches common
  free-form usage: Unity `Rect` callers and non-primary pointer buttons can
  use call-site identity without minting throwaway numeric ids.
- `NowControls.Interact(...)` can now resolve call-site identity directly, or
  combine an optional `NowId` with a captured fallback identity, so custom
  controls do not need a separate `SiteId` / `GetControlId` step before
  running the standard pointer/focus/submit bundle.
- `NowLayout.Area(...)`, `Horizontal(...)`, and `Vertical(...)` now accept
  `Vector4` padding overloads for per-side padding without constructing a
  `NowLayoutOptions` value.
- `NowInteraction` now exposes `GetId(...)` and `State<T>(...)` helpers for
  deriving per-control sub-state keys without spelling out
  `NowInput.GetId(interaction.id, ...)`.
- `NowControlState.Repeat(id, key, ...)` now handles named repeat timers
  without manually deriving sub-ids.
- `NowControlState.Transition(...)`, `Repeat(...)`, and `PressAnimation(...)`
  now accept `NowInteraction` directly for common custom-control animation
  state.
- `NowControlState.Get<T>(id, key)` and `Warmup<T>(id, key, ...)` now cover
  named sub-state slots without manually deriving ids first.

### Changed

- Breaking: `NowGlassFrameDiagnostics` no longer exposes an allocated
  `entries` array. Use the new indexed/copy APIs on `NowGlassSettings`
  instead; aggregate frame totals remain on `lastFrameDiagnostics`.
- `NowWorldGraphic.glassBackdropMode` now uses three host choices:
  `TintOnly`, `Camera`, and `CameraAndWorld`. Blur is controlled by the
  `Now.Glass(...)` blur requests, and blurred world glass protects
  foreground scene depth automatically. The old world glass depth-mode property
  is obsolete and no longer changes rendering.
- Context menus now fit themselves inside the active NowUI surface when opened
  near the right or bottom edge.

## [0.1.0] - 2026-06-11

First versioned release; everything below is the state of the package at the
point it became installable through UPM.

### Added

- Code editor line shortcuts and key repeat: Ctrl+D duplicates the current
  line (or selected lines), and Ctrl+C / Ctrl+X with no selection copy / cut
  the whole line. Newlines and Tab now repeat while held, like characters
  (the text input frame gained `enterHeld` / `tabHeld`, plus a
  `duplicatePressed` chord). TextArea's Enter repeats while held too.
- Code editor rendering: rounded corners no longer fight the gutter and
  status bar. The editor now draws a rounded surface fill, gives the gutter
  and status bar matching rounded outer corners, and lays the outline border
  on top so every inner seam is covered. Draggable scrollbars (vertical and
  horizontal) appear when the content overflows, with thumbs sized to the
  viewport; dragging a thumb scrolls without moving the caret.
- Immediate-mode drawing API (`Now.Rectangle`, `Now.Text`, `Now.Lottie`) with
  per-material mesh batching.
- MSDF text rendering with dynamic atlas pages, runtime font compilation, a
  contextual font stack (`Now.Font`), and color-font (emoji) import.
- Flexbox-style layout system (`NowLayout`) with deferred and same-frame
  measurement modes.
- Pointer, touch, keyboard, and gamepad input with an immediate-mode
  interaction API (`NowInput.Interact`).
- Lottie vector animation playback with a native tessellator and managed
  fallback.
- UGUI integration (`NowGraphic`), render-pipeline integration for URP and
  HDRP, and RenderTexture/IMGUI bridges.
- Theme tokens and presets (`NowThemeAsset`).
- UI scaling for high-DPI displays (`Now.StartUI(float uiScale)`,
  `NowScreen.recommendedUIScale`) and safe-area helpers
  (`NowScreen.safeArea`).
- Native plugins (font compiler + vector tessellator) for Windows x64,
  Linux x64, macOS x64/arm64, WebGL, Android arm64-v8a, and iOS arm64, built
  by a single auto-triggering CI workflow.
- Managed font compiler fallback: a pure-C# TrueType parser plus a
  Burst-compiled SDF baker that activates automatically on platforms without
  the native plugin (and via `NowFontCompiler.forceManagedCompiler`), so text
  renders on every Unity platform. TrueType outlines only; CFF and color
  emoji fonts still require the native compiler.
- Burst-compiled managed Lottie tessellation: fills and strokes on the
  managed fallback path run as Burst jobs with output identical to the
  scalar tessellator (verified element-by-element in tests). Trim paths and
  matte-clipped strokes keep the scalar route.
- Play-mode rendering test suite reading back real rendered pixels for
  rectangles, text (both font compilers), Lottie, and the GL camera path.
- Controls library: Button, Checkbox, Radio, Slider, TextField, Dropdown and
  ScrollView in the fluent builder style — `NowLayout.*` for layout flow,
  `Now.*` for explicit rects, and `Begin()` content scopes on Button,
  Checkbox and Radio for custom content (icons, sub-labels) with results
  readable inside the scope — theme-integrated with enum styles
  (`NowRectangleStyle`/`NowTextStyle`/`NowColorToken`/...; string preset ids
  remain the low-level theme layer), with
  keyboard/gamepad focus (`NowFocus`: spatial navigation,
  submit activation), per-control ephemeral state and timing helpers
  (`NowControlState`), id scopes, ambient clipping (`Now.Mask`), an
  overlay layer with input occlusion (`NowOverlay`), frame-sampled text
  editing input (`NowTextInput`) and a headless single-line editing
  engine (`NowTextEdit`, surrogate-safe, shaped-cluster caret hit-testing).
  Custom controls build on the same public primitives — see
  Documentation~/Controls.md. UGUI hosting is first-class: `NowGraphic`
  auto-rebuilds while hovered or when a control requests a repaint,
  staying fully retained otherwise.
- Multi-line text editing: `NowLayout.TextArea()` / `Now.TextArea(rect)` with
  modern editor ergonomics — word wrap that preserves every character (words
  wider than the area hard-split), caret up/down with a pixel goal column,
  Home/End per visual line and Ctrl+Home/End per document, shift-selection on
  every movement, click/drag and double-click word selection, Enter inserts a
  newline while Escape blurs, Ctrl+Backspace/Delete word deletion, multi-line
  copy/cut/paste (CRLF normalized) through `NowClipboard`, height that
  grows with content between `SetLines(min, max)` plus scroll-to-caret, wheel
  scrolling and a slim scroll indicator, and the multiline on-screen keyboard
  on mobile. The line layout (`NowTextArea.LayoutLines`) is public for custom
  editors, and the input frame gained up/down arrow keys.
- Code editor extension (`NowUI.Extensions.CodeEditor`, its own assembly):
  an embeddable editor with syntax highlighting (line tokenizers with
  cross-line state), validation squiggles with hover tooltips and a status
  bar whose error message jumps the caret on click, auto-closing pairs
  (insert/skip-over/wrap-selection/backspace-both), Enter auto-indent with
  brace expansion, Tab indent / Shift+Tab dedent (multi-line with a
  selection), smart Home, undo/redo with typing coalescing, line numbers,
  current-line highlight, two-axis scrolling with caret-into-view, and the
  standard selection/clipboard/IME/focus conventions. Ships with a JSON
  profile (full validating parser with positioned human messages) and a
  markdown-source profile that delegates fenced blocks to the registered
  language of their info string — one system, two languages, extensible via
  `NowCodeLanguage.Register`. The text input frame gained Tab and
  undo/redo keys. See Documentation~/CodeEditor.md and the docs browser's
  "Code editor" page.
- Layout groups and rects take their common settings as optional parameters:
  the historical `NowLayout.Horizontal(spacing: 8,
  alignItems: NowLayoutAlign.Center)` and
  `Vertical(spacing: 10, stretchWidth: true)`,
  `Area(rect, padding: 16, spacing: 8)` (scope, callback and id-keyed forms)
  and `Rect(height: 22, stretchWidth: true)` — no more
  `new NowLayoutOptions().Set...` chains inside `using` headers. The
  `NowLayoutOptions` overloads remain for everything beyond the common set.
  These historical immediate-scope overloads were renamed to
  `HorizontalScope(...)` and `VerticalScope(...)` when `Horizontal` and
  `Vertical` became fluent container aliases.
- Measure passes resolve the same control ids as the real pass: occurrence
  salting now counts in a per-pass table instead of being skipped while
  passive, so loop-salted controls and `NowLayout.ContentRect` reservations
  no longer collide during layout measurement. `NowMarkdown.Document(string).Draw()`
  also takes identity from its caller, so several markdown blocks can
  interleave with other layout content (this is what the docs browser's
  live demo page does).
- Custom-controls guide (Documentation~/CustomControls.md): restyle via themes, wrap
  variants (forwarding caller info so identity stays per call site), reshape
  with custom hit shapes on the standard interaction bundle, and build from
  scratch — plus a docs browser scene (`Assets/Scenes/DocsScene.unity`) that
  renders the package Documentation~ folder through the markdown extension with a side menu,
  relative-link navigation, a live demo page running the guide's code, and
  a Lottie demo page (gallery, scrubbing via `SetNormalizedTime`, sizes,
  tinting) fed by an inspector-assignable asset array.
- IME composition in TextField and TextArea: the pre-edit text renders
  inline at the caret (underlined) without touching the value, editing keys
  belong to the IME until commit, and committed characters insert normally.
  The IME is enabled on focus and the caret position is reported for the
  candidate window each frame (`NowTextInput.setImeEnabled` /
  `setCompositionCursor` are replaceable for non-screen hosts). Both
  keyboard backends feed `NowTextInputFrame.composition`.
- Triple-click selects a line: in TextArea (the hard, newline-delimited
  line) and in `NowTextSelection` regions including markdown documents.
  Built on `NowControlState.ClickStreak` (consecutive-click counter) and
  `NowTextEdit.SelectLine`, both public for custom controls.
- Mutual UGUI pointer occlusion: UGUI drawn above NowUI now blocks NowUI
  hovers and clicks (EventSystem raycast gating in both the UGUI-hosted and
  screen input providers, drags preserved), completing the existing
  raycastTarget blocking in the other direction. EventSystem selection and
  NowUI focus are also mutually exclusive (`NowFocus.respectEventSystem`).
- GitHub-flavored Markdown extension (`NowUI.Extensions.Markdown`, its own
  assembly): headings, emphasis/strong/strikethrough, inline code, fenced
  code blocks with syntax highlighting (csharp/json/C-like), quotes,
  nested + task lists, pipe tables with alignment, links and autolinks,
  and images (downloaded asynchronously, aspect-scaled to width) — rendered
  through Now/NowLayout with theme colors, word wrap, width-cached layout
  (steady-state draws allocate nothing) and clickable links reported via
  `NowMarkdownResult`. No HTML, no JavaScript. See Documentation~/Markdown.md.
- Extension-author DX round (lessons from building the markdown extension):
  `NowTextWrap` brings word wrap to the core (layout once into positioned
  runs measured straight off the source string, draw for many frames);
  `theme.ResolveText(style)` resolves a themed text style with the ambient
  font and no rect/mask — the safe starting point for custom drawing;
  `MeasureText(string, start, length)` measures ranges without substring
  allocation; `NowInput.CombineId(a, b)` is the blessed sub-element id
  mint, and a new id-less `NowInput.Interact(rect)` overload derives
  identity from the call site with per-frame occurrence salting (loops over
  sub-elements need no ids at all); `NowLayout.ContentRect()` codifies the
  frame-late reserve-draw-measure-repaint pattern for content whose height
  depends on its width, with the last height stored per call site so the
  caller manages no state (`var c = NowLayout.ContentRect(); ...;
  c.End(measuredHeight);`).
- Image and sprite rendering on rectangles:
  `Now.Rectangle(rect).SetTexture(texture)` draws any texture with the full
  rectangle feature set (rounded corners, tint, outline, masks) in both
  render paths; `SetSprite(sprite)` resolves atlas sub-rects;
  `SetSprite(sprite, sliced: true)` draws a 9-slice from the sprite border
  (corners pixel-fixed, edges/center stretched, seam-free, collapsing
  gracefully when the rect is smaller than the borders); `SetUV(rect)`
  samples a sub-region; `SetPreserveAspect()` letterboxes instead of
  stretching.
- Context menus in the core: `NowContextMenu` (overlay-layer popup, one
  open at a time, closes on selection/outside-press/cancel) with an
  immediate-mode Open/Begin/Item/End API. Open menus are modal: everything
  beneath is pointer-blocked (no hover, clicks, or wheel — the anchor
  position stays meaningful) and an attempted scroll dismisses the menu,
  matching browser behavior. `NowTextSelection` reports
  right-clicks (selection preserved) and gained `SelectAll`/`GetSelection`
  by id; markdown wires Copy and Select All onto right-click for both code
  blocks and paragraphs.
- Right-clicking a markdown image offers "Copy image address" (Unity has
  no managed image-clipboard API, so a bitmap copy that other programs
  could paste is not possible — no fake affordance is shown). Image rects
  are excluded from text-selection presses.
- One clipboard hook: `NowClipboard` (`setText`/`getText`, default
  system clipboard) now backs every copy/paste path — selection Ctrl+C,
  text field copy/cut/paste, markdown copy buttons and context menus.
  Replace it once per platform and everything follows; the previously
  environment-skipped clipboard round-trip test is now deterministic
  through it.
- Document-wide selection: dragging selects across every selectable block
  — paragraphs, headings and code blocks in one sweep, like a webpage —
  over a document-flattened text (blocks separated by blank lines).
  `NowTextSelection` splits into `Interact` (one input pass for the whole
  document, exclusion-rect list for copy buttons) and `DrawHighlights`
  (per-region slices so highlights layer between panel fills and text),
  with per-segment font sizes so headings and code hit-test exactly.
  Right-click menus act on the document selection; Copy only appears when
  something is selected. Also fixed a stale overlay block: queries roll
  the block registry forward, so a closed context menu releases the
  pointer (scroll/hover no longer stay dead).
- Markdown paragraphs and headings are selectable, not just code blocks:
  styled words register as selection segments over a flattened plain text
  (copy gives readable text with spaces and line breaks), with hit testing
  resolving segments by row and x, and highlights bridging the gaps
  between words.
- Text selection in the core: `NowTextSelection` gives any text region
  browser-style selection — press/drag selects, double-click selects a
  word, Ctrl/Cmd+A selects all, Ctrl/Cmd+C copies (replaceable handler) —
  over caller-positioned lines, with focus integration so clicking
  elsewhere deselects, plus `NowTextEdit.SelectWord`. Markdown code blocks
  are selectable with it, like a website: drag to copy parts, the Copy
  button still takes the whole block.
- Markdown: multi-word links behave as one link — all words share a single
  interaction (press one word, release on another, still a click), hovering
  any word highlights the whole link, and underline/strikethrough
  decorations merge across spaces into continuous lines (separate
  strikethroughs never bridge).
- Markdown: code blocks have a Copy button (hover-tinted, "Copied!"
  feedback; handler replaceable via `NowMarkdownDocument.copyToClipboard`),
  images inside links are clickable, and non-http image paths load from
  `Resources` so bundled art works offline.
- Span text APIs for zero-GC dynamic text: `NowText.Draw(ReadOnlySpan<char>)`
  and `Measure(ReadOnlySpan<char>)` (plus `NowFontAsset.MeasureText` span
  overload) — format counters/timers into a reusable char buffer and draw
  the span; no string is ever created. Span draws use the per-codepoint
  path (shaping is keyed by string). The zoo's FPS counter demonstrates
  the pattern.
- Dropdowns no longer allocate every frame while closed: the popup's
  deferred closure lived in Draw's scope, so its display class was
  allocated at method entry even on the early-return path; it now lives in
  a method that only runs while the popup is open.
- Per-frame GC eliminated in the text pipeline: the shaped draw and
  measure paths copied the string (`Substring`) once or twice per call
  even for single-segment text — the common case now passes the original
  string through untouched. Constants are truly zero-alloc end to end.
- Fully masked content is culled before the work, not after: text scrolled
  out of a viewport skips shaping lookups, glyph resolution and advance
  math entirely, and fully masked Lottie draws skip tessellation. Hidden
  scroll content now costs ~nothing instead of "everything but the quads".
- Profiler instrumentation: `NowProfiler` exposes "Now.*"
  `ProfilerMarker`s around every subsystem — graphic rebuild, measure pass
  vs draw pass, mesh upload, CanvasRenderer page assignment, per-string
  text drawing, HarfBuzz shaping, glyph baking, Lottie tessellation,
  overlay flush, and the screen path's GL submission. Markers compile out
  of non-development builds. Also removed the last per-frame string
  allocation in the library (dropdown popup item ids).
- `NowGraphic` implements `ILayoutElement`: with opt-in Drive Layout Size it
  reports the measured NowLayout content extent as its
  preferred size, so it participates in UGUI LayoutGroups and
  ContentSizeFitters like any built-in graphic. Frame-late, like all
  NowLayout measurement; `measuredContentSize` exposes the value.
- Control interaction polish: clicking empty space clears focus; text
  fields lock spatial navigation while editing (arrows move the caret and
  WASD types instead of moving focus), reset the caret blink on every
  caret move so a moving caret stays visible, draw a full-height caret,
  and support Ctrl+Backspace / Ctrl+Delete word deletion
  (`NowTextEdit.Backspace`/`Delete` gained a word flag). Scroll wheel
  ticks are normalized (Windows reports ±120 per notch through the input
  system, which made scroll views jump to the edges), and the scrollbar's
  whole track is now the grab target with jump-to-click. Rectangle pixel
  snapping rounds edges instead of truncating origin and size, which had
  been shifting nested glyphs (radio dots, checkmarks) visibly off-center
  at fractional layout positions.
- An empty mask now means "no mask": styles built from a default rect carried
  a zero-size mask that clipped everything they drew (text fields' content
  was invisible). Ambient `Now.Mask` scopes still clip such draws normally.
- Missing bold/italic font variants now fall back to the regular face
  instead of rendering nothing (`SetBold` on a single-face font previously
  produced invisible text).
- Thin rectangle outlines render solid: an outline narrower than one
  anti-aliasing width used to sit entirely inside the edge fade and came out
  as a washed-out, corner-glitchy sliver; the shader now draws at least one
  AA width of it.
- Default masks now leave breathing room: a rectangle/text/Lottie draw whose
  mask was never set explicitly (it defaults to the element's own rect) is
  outset by the SDF falloff — plus blur/outline for rectangles, glyph
  overhang for text — so anti-aliasing is no longer clipped hard at the
  bounds. Explicit `SetMask` rects stay exact.
- Fixed control labels drawn through `NowControls.DrawLeftLabel` (checkbox,
  radio, dropdown values, popup items) rendering nothing: the style carried
  a zero-size mask from its default-rect construction, which clips
  everything. They now clip to the label area.
- Zoo example (`NowZooExample`): one component exercising every feature —
  styled buttons, content scopes, toggles, radios, sliders, text fields,
  dropdowns, a scroll-view event log, theme swatches, Lottie, masks, and
  align-items.
- Automatic control identity from the call site: the control factories
  capture `[CallerFilePath]`/`[CallerLineNumber]`, so every textual call
  site is its own control and labels are purely visual — duplicate labels
  never collide, renaming a label keeps state, sliders need no manual ids,
  and `Begin()` content scopes need no identity string at all
  (`NowLayout.Button().Begin()`). Loop iterations over one site are salted
  by per-frame draw order; `SetId`, the optional string ids on
  TextField/Dropdown/ScrollView, and `NowControls.IdScope` anchor identity
  to data when items can reorder or one control draws from several code
  paths. Custom controls opt in via `NowControls.SiteId` +
  `NowControls.GetControlId(int)`. Ids are session-scoped and never
  persisted.
- Group-level cross-axis alignment: `NowLayoutOptions.SetAlignItems`
  (flexbox `align-items`) sets the default alignment for a group's children,
  with per-child `SetAlign` overriding; exposed on the `Begin()` controls
  (`NowLayout.Button("id").SetAlignItems(NowLayoutAlign.Center).Begin()`)
  to vertically center mixed-height content. Also fixed auto-sized
  containers measuring a cross-stretched child group's allocation instead
  of its actual content, which locked `Begin()` controls at their
  first-frame width.
- Bundled Roslyn analyzer (`Runtime/Analyzers/NowUI.Analyzers.dll`, applies
  to every assembly referencing NowUI): NOWUI001 warns when a builder is
  discarded as a bare statement (`NowLayout.Label("Hi");` without `.Draw()`),
  NOWUI002 warns when a using-only scope (`Now.Mask`, `Begin()` scopes, ...)
  is discarded and can therefore never be disposed. Both rules are exact —
  no heuristics — and attribute-driven (`[NowBuilder]`, `[NowConsumer]`,
  `[NowScope]`) so custom controls get the same checks. Sources in
  `Assets/NowUI/Analyzers~`.
- HarfBuzz text shaping (`Now.textShaping`, on by default): ligatures,
  kerning, and complex-script forms through the nowui-msdf v4 plugin, with
  shaped glyphs baked by the managed compiler. Measurement uses the same
  shaped runs as drawing. Segments the shaper cannot fully cover (missing
  glyphs, color emoji, platforms without the plugin) automatically render
  through the per-codepoint path with font fallbacks.
