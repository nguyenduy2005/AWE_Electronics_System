-- Update products with detailed, professional descriptions based on real product specifications
-- Run this after AddProductDescriptionColumn.sql

-- Smartphones
UPDATE Products SET Description = 
    'iPhone 15 Pro Max - Apple flagship with Grade 5 Titanium frame, ultra-lightweight and durable. A17 Pro 3nm chip (first on smartphone), 6-core GPU with Ray Tracing support. 48MP camera with 5x optical zoom periscope lens (120mm equivalent), 1/1.28-inch main sensor. 6.7-inch Super Retina XDR display, ProMotion 120Hz, 2000 nits peak brightness. USB-C port with USB 3 speed (10Gbps), supports ProRes 4K 60fps external recording. Action Button replaces mute switch. 4422mAh battery, 27W fast charging, 15W MagSafe wireless.'
WHERE Name LIKE '%iPhone 15 Pro Max%';

UPDATE Products SET Description = 
    'Samsung Galaxy S24 Ultra - Premium flagship with Titanium Armor frame. Snapdragon 8 Gen 3 for Galaxy, 12GB RAM, up to 1TB storage. 200MP main camera with OIS, 50MP 5x optical telephoto, 10MP 3x optical, 12MP ultra-wide. 6.8-inch Dynamic AMOLED 2X QHD+ (3088x1440), 120Hz adaptive, 2600 nits peak, Gorilla Armor anti-reflective. Integrated S Pen with 2.8ms latency. Galaxy AI with Circle to Search, Live Translate, Chat Assist. 5000mAh battery, 45W fast charge, 15W wireless. IP68 water resistant.'
WHERE Name LIKE '%Samsung Galaxy S24%';

UPDATE Products SET Description = 
    'Google Pixel 8 Pro - AI-first smartphone with custom Tensor G3 chip designed by Google, optimized for Machine Learning. 50MP camera with Samsung GNV 1/1.31-inch sensor, OIS, 48MP 5x optical telephoto, 48MP ultra-wide with Macro Focus. AI features: Magic Eraser, Photo Unblur, Best Take, Audio Magic Eraser, Magic Editor. 6.7-inch LTPO OLED QHD+ (2992x1344), 1-120Hz adaptive, 2400 nits peak. 7 years of OS and security updates. Temperature sensor. 5050mAh battery, 30W fast charge. IP68. Pure Android with Gemini AI.'
WHERE Name LIKE '%Google Pixel 8%';

UPDATE Products SET Description = 
    'OnePlus 12 - Flagship killer with Snapdragon 8 Gen 3, LPDDR5X RAM up to 24GB, UFS 4.0 up to 1TB. Hasselblad 4th gen camera: 50MP Sony LYT-808 1/1.4-inch sensor with OIS, 64MP 3x periscope, 48MP 114-degree ultra-wide. 6.82-inch LTPO4 AMOLED 2K (3168x1440), 1-120Hz ProXDR, 4500 nits peak, Dolby Vision. 5400mAh battery with 100W SUPERVOOC (0-100% in 24 mins), 50W wireless. Dual Stereo Speakers with Dolby Atmos. OxygenOS 14 based on Android 14. IP65 water resistant.'
WHERE Name LIKE '%OnePlus 12%';

UPDATE Products SET Description = 
    'Xiaomi 14 Ultra - Premium camera phone in partnership with Leica. 50MP Sony LYT-900 1-inch main sensor, variable aperture f/1.63-4.0, OIS. 50MP 3.2x telephoto and 50MP 5x periscope. 50MP ultra-wide with autofocus. Leica Summilux lens with 8-layer anti-flare coating. Snapdragon 8 Gen 3, 16GB RAM, 512GB UFS 4.0. 6.73-inch LTPO AMOLED 2K, 1-120Hz, 3000 nits. Optional Photography Kit with grip and filter. 5000mAh, 90W HyperCharge, 80W wireless. IP68 water resistant.'
WHERE Name LIKE '%Xiaomi 14%';

-- Laptops
UPDATE Products SET Description = 
    'MacBook Pro 14-inch M3 - Professional laptop with Apple M3 chip on 3nm process. 8-core CPU (4 performance + 4 efficiency), 10-core GPU, 16-core Neural Engine. 8-24GB Unified Memory, 512GB-2TB SSD at 5GB/s speed. 14.2-inch Liquid Retina XDR display (3024x1964), 254ppi, ProMotion 120Hz, HDR 1600 nits peak, XDR 1000 nits sustained, P3 wide color. 72.4Wh battery up to 17 hours video playback, fast charge 50% in 30 mins. Ports: 3x Thunderbolt 4, HDMI 2.1, MagSafe 3, SD card, headphone jack. 1080p webcam with Center Stage. 6-speaker system with Spatial Audio.'
WHERE Name LIKE '%MacBook Pro 14%';

UPDATE Products SET Description = 
    'Dell XPS 15 9530 - Premium laptop with 15.6-inch OLED 3.5K display (3456x2160), 100% DCI-P3, 400 nits, DisplayHDR 500, touch. Intel Core i7-13700H 14-core or i9-13900H 14-core. NVIDIA GeForce RTX 4060/4070 Laptop GPU. Up to 64GB DDR5 RAM, up to 8TB PCIe 4.0 SSD. CNC aluminum design with carbon fiber palm rest, 4-sided InfinityEdge bezel only 5.2mm. 86Wh battery up to 13 hours. Backlit keyboard, precision trackpad, fingerprint reader, Windows Hello IR camera. 1.86kg weight. Thunderbolt 4 x2, USB-C 3.2, SD card slot.'
WHERE Name LIKE '%Dell XPS 15%';

UPDATE Products SET Description = 
    'ASUS ROG Strix G16 (2024) - Gaming laptop with Intel Core i9-14900HX 24-core, NVIDIA GeForce RTX 4070 Laptop GPU 8GB GDDR6 140W. 16-inch ROG Nebula QHD+ display (2560x1600) 240Hz, 3ms, 100% DCI-P3, Dolby Vision, G-Sync, MUX Switch. 32GB DDR5 5600MHz RAM (2x16GB), 1TB PCIe 4.0 SSD. Intelligent Cooling with Liquid Metal thermal compound, 2 Arc Flow fans, 4 heat pipes. Per-key RGB keyboard with 4 hotkeys. Aura Sync RGB. 90Wh battery. WiFi 6E, Bluetooth 5.3. 2.5kg weight.'
WHERE Name LIKE '%ASUS ROG Strix%' OR Name LIKE '%Asus ROG%';

UPDATE Products SET Description = 
    'ASUS ZenBook 14 OLED UX3405 - Ultrabook with Intel Core Ultra 7 155H (AI PC), Intel Arc integrated GPU. 14-inch OLED 3K display (2880x1800) 120Hz, 100% DCI-P3, 600 nits, VESA DisplayHDR True Black 500, Pantone Validated. 32GB LPDDR5X RAM, 1TB PCIe 4.0 SSD. Ultra-thin 14.9mm CNC aluminum design, 1.2kg lightweight. 75Wh battery up to 15 hours video. ErgoSense backlit keyboard, NumberPad 2.0 on touchpad, fingerprint, IR camera Windows Hello. Thunderbolt 4 x2, USB-A 3.2, HDMI 2.1, microSD. Harman Kardon speakers with Dolby Atmos.'
WHERE Name LIKE '%ASUS ZenBook%' OR Name LIKE '%Asus ZenBook%';

UPDATE Products SET Description = 
    'HP Spectre x360 14 (2024) - Premium 2-in-1 convertible laptop Intel Evo Edition. Intel Core Ultra 7 155H, Intel Arc Graphics. 14-inch OLED 2.8K display (2880x1800) touch, 120Hz, 100% DCI-P3, 500 nits. 32GB LPDDR5X RAM, 2TB PCIe 4.0 SSD. Gem-cut CNC aluminum design with 360-degree hinge, 4-sided micro-edge bezel. 68Wh battery up to 16 hours, fast charge 50% in 30 mins. HP Palette with AI-enhanced creative tools. MPP 2.0 stylus included. Bang & Olufsen quad speakers. 5MP AI camera with auto-framing. 1.34kg weight.'
WHERE Name LIKE '%HP Spectre%';

UPDATE Products SET Description = 
    'Lenovo ThinkPad X1 Carbon Gen 11 - Flagship business ultrabook with Intel vPro platform. Intel Core i7-1365U or i7-1370P 14-core. 14-inch 2.8K OLED display (2880x1800) 400 nits or 2.2K IPS 300 nits. Up to 64GB LPDDR5 RAM, up to 2TB PCIe 4.0 SSD with Opal 2.0 encryption. MIL-STD-810H durability tested with 12 methods, 26 procedures. Iconic ThinkPad keyboard with TrackPoint, spill-resistant, backlit. Fingerprint reader, IR camera with human presence detection. 57Wh battery up to 15 hours. Thunderbolt 4 x2, USB-A x2, HDMI 2.0b. Carbon fiber top, magnesium bottom. 1.12kg.'
WHERE Name LIKE '%ThinkPad X1%';

UPDATE Products SET Description = 
    'Microsoft Surface Laptop 5 - Premium laptop with 13.5-inch (2256x1504) or 15-inch (2496x1664) PixelSense touch display, 3:2 aspect ratio, Dolby Vision IQ. Intel Core i5-1235U or i7-1255U 12th Gen. Intel Iris Xe Graphics. Up to 32GB LPDDR5x RAM, 256GB-1TB removable SSD. Aluminum body with Alcantara fabric or metal palm rest. Up to 18 hours battery (13.5-inch) or 17 hours (15-inch). Omnisonic Speakers with Dolby Atmos, Studio Mics. Windows Hello HD face camera. USB-C, USB-A, Surface Connect, headphone jack. 1.27kg (13.5-inch).'
WHERE Name LIKE '%Surface Laptop%';

UPDATE Products SET Description = 
    'Acer Swift 3 SF314 - Value ultrabook with Intel Core i5-1335U or i7-1355U. Intel Iris Xe Graphics. 14-inch Full HD IPS (1920x1080) 100% sRGB or 2.8K OLED display, ComfyView anti-glare. Up to 16GB LPDDR5 RAM, up to 1TB PCIe Gen 4 SSD. Thin 15.9mm aluminum design, 1.2kg lightweight. 56Wh battery up to 12 hours. Fingerprint reader, Acer PurifiedVoice with AI noise reduction. WiFi 6E, Bluetooth 5.2. USB-C (Thunderbolt 4), USB-C 3.2, USB-A 3.2 x2, HDMI 2.1. 1080p FHD webcam with TNR.'
WHERE Name LIKE '%Acer Swift%';

UPDATE Products SET Description = 
    'MSI Stealth 16 Studio A13V - Premium gaming laptop with Intel Core i9-13900H 14-core, NVIDIA GeForce RTX 4080 Laptop GPU 12GB GDDR6 175W. 16-inch Mini LED UHD+ display (3840x2400) 120Hz, 1000 nits, 100% DCI-P3, DisplayHDR 1000 or QHD+ 240Hz option. 64GB DDR5 5200MHz RAM, 2TB PCIe 4.0 SSD RAID 0. Cooler Boost 5 cooling with Phase Change thermal pad. Per-key RGB SteelSeries keyboard. Thunderbolt 4, USB-C 3.2, USB-A 3.2 x2, SD Express, HDMI 2.1. CNC aluminum chassis. 2.0kg weight.'
WHERE Name LIKE '%MSI Stealth%';

UPDATE Products SET Description = 
    'Alienware m18 R2 - Massive gaming laptop with Intel Core i9-14900HX 24-core or AMD Ryzen 9 7945HX 16-core. NVIDIA GeForce RTX 4090 Laptop GPU 16GB GDDR6 175W. 18-inch QHD+ display (2560x1600) 165Hz, 3ms, 100% DCI-P3, G-Sync or FHD+ 480Hz 3ms option. Up to 64GB DDR5 5600MHz RAM, up to 9TB PCIe 4.0 SSD RAID 0. Cherry MX ultra-low profile mechanical keyboard, per-key RGB AlienFX. Cryo-tech cooling with Element 31 thermal compound. Thunderbolt 4, USB-C x2, USB-A x3, HDMI 2.1, miniDP 1.4. 4kg weight.'
WHERE Name LIKE '%Alienware%';

UPDATE Products SET Description = 
    'Razer Blade 16 (2024) - Premium gaming laptop with Intel Core i9-14900HX 24-core, NVIDIA GeForce RTX 4090 Laptop GPU 16GB GDDR6 175W TGP. 16-inch Dual-mode Mini LED display: 4K 120Hz mode for creators or FHD+ 240Hz mode for gaming, 1000 nits, 100% DCI-P3. 32GB DDR5 5600MHz RAM, 1TB PCIe 4.0 SSD. Vapor chamber cooling system. Per-key RGB Razer Chroma keyboard. 15.75mm thin CNC aluminum unibody. 1080p IR webcam. Thunderbolt 4 x2, USB-C 3.2, USB-A 3.2 x3, HDMI 2.1, UHS-II SD reader. THX Spatial Audio. 2.45kg weight.'
WHERE Name LIKE '%Razer Blade%';

-- Tablets
UPDATE Products SET Description = 
    'iPad Pro 12.9-inch M2 (6th gen) - Professional tablet with Apple M2 chip, 8-core CPU, 10-core GPU. 12.9-inch Liquid Retina XDR mini-LED display (2732x2048), 2596 local dimming zones, ProMotion 120Hz, P3 wide color, True Tone, 1000 nits full-screen, 1600 nits HDR peak. 12MP Wide + 10MP Ultra Wide rear cameras with LiDAR Scanner. 12MP Ultra Wide front camera with Center Stage. Face ID. Thunderbolt/USB 4 up to 40Gbps. WiFi 6E, optional 5G. Apple Pencil hover support, Magic Keyboard compatible. 40.88Wh battery up to 10 hours. 682g weight.'
WHERE Name LIKE '%iPad Pro%';

UPDATE Products SET Description = 
    'Samsung Galaxy Tab S9 Ultra - Largest Android tablet with 14.6-inch Dynamic AMOLED 2X WQXGA+ display (2960x1848), 120Hz, 930 nits, Vision Booster. Snapdragon 8 Gen 2 for Galaxy, 12/16GB RAM, 256GB-1TB storage, microSD up to 1TB. 13MP + 8MP ultra-wide rear cameras, 12MP + 12MP ultra-wide front cameras. S Pen included with 2.8ms latency. First flagship tablet with IP68 water resistance. Quad AKG speakers with Dolby Atmos. 11200mAh battery, 45W fast charging. Optional Book Cover Keyboard. DeX mode. 732g weight.'
WHERE Name LIKE '%Samsung Galaxy Tab S9%';

-- Headphones & Audio
UPDATE Products SET Description = 
    'Sony WH-1000XM5 - Flagship over-ear headphones with world-leading noise cancellation technology. 8 microphones + 2 processors for Dual Noise Sensor Technology, auto-optimizes for environment. 30mm carbon fiber composite driver. LDAC codec supports Hi-Res Audio 990kbps. 360 Reality Audio with head tracking. Multipoint connects 2 devices. 30 hours battery (ANC on) or 40 hours (ANC off), 3-min quick charge for 3 hours playback. Wear Detection auto-pause. Speak-to-Chat. HD calling with AI noise reduction. Folds flat, 250g lightweight.'
WHERE Name LIKE '%Sony WH-1000XM5%';

UPDATE Products SET Description = 
    'AirPods Pro 2 (USB-C) - Premium true wireless earbuds with new H2 chip. Active Noise Cancellation 2x better than previous gen. Adaptive Transparency for natural sound. Personalized Spatial Audio with dynamic head tracking. Custom Apple driver and amplifier. Conversation Awareness auto-lowers volume and enhances voices. Adaptive Audio intelligently blends ANC and Transparency. Case with speaker for Find My, lanyard loop, USB-C/Apple Watch/MagSafe/Qi charging. 6 hours battery (earbuds), 30 hours total. IP54. Hearing aid feature (beta).'
WHERE Name LIKE '%AirPods Pro%';

UPDATE Products SET Description = 
    'Samsung Galaxy Buds2 Pro - True wireless earbuds with 24-bit Hi-Fi audio, 48kHz sampling rate. 2-way driver (10mm woofer + 5.3mm tweeter) for wide frequency range. Intelligent ANC with 3 SNR levels. 360 Audio with head tracking, Direct Multi Channel for 5.1/7.1 content. Voice Detect auto-switches to Ambient mode when speaking. HD Voice with 3 mics + bone conduction sensor. SmartThings Find. 5 hours battery ANC on (8 hours off), 18 hours with case (29 hours off). IPX7 earbuds, IPX4 case. Seamless switching in Galaxy ecosystem. 5.5g per earbud.'
WHERE Name LIKE '%Galaxy Buds%';

UPDATE Products SET Description = 
    'Bose QuietComfort Ultra Headphones - Premium headphones with Immersive Audio spatial sound, CustomTune auto-calibrates to your ears. Quiet Mode with strongest Bose noise cancellation, Aware Mode with ActiveSense. Proprietary Bose driver with TriPort acoustic architecture. 24 hours battery with Immersive Audio, 15-min quick charge for 2.5 hours. Multipoint Bluetooth. Snapdragon Sound with aptX Adaptive. Adjustable EQ in app. Premium protein leather and fabric materials, folds flat. USB-C charging. 250g weight.'
WHERE Name LIKE '%Bose QuietComfort%';

UPDATE Products SET Description = 
    'JBL Flip 6 - Portable Bluetooth speaker with JBL Original Pro Sound, 44x80mm racetrack driver and dual passive radiators. PartyBoost connects multiple JBL speakers. IP67 fully waterproof and dustproof - can be submerged in 1m water for 30 minutes. 12 hours battery with Bluetooth 5.1. 20W power (30W peak). Frequency response 63Hz-20kHz. USB-C charging. Multiple colors: Black, Blue, Red, Teal, Pink, Grey, White, Squad camo. Dimensions 178x68x72mm, 550g weight. JBL Portable app for EQ adjustment.'
WHERE Name LIKE '%JBL Flip%';

UPDATE Products SET Description = 
    'Sonos Arc - Premium smart soundbar with Dolby Atmos 3D sound, 11 high-performance drivers: 8 woofers + 3 silk dome tweeters (2 side-firing for Atmos). Trueplay tuning auto-optimizes sound for your room (iOS). Speech Enhancement mode boosts dialogue. Night Sound mode. Apple AirPlay 2, Spotify Connect, Amazon Alexa, Google Assistant built-in. HDMI eARC, optical adapter included. Sonos S2 app. Connect Sub and surrounds for 5.1.2 system. Dimensions 1142x87x116mm, 6.25kg weight. WiFi, Ethernet connectivity.'
WHERE Name LIKE '%Sonos Arc%';

UPDATE Products SET Description = 
    'Marshall Stanmore III - Bluetooth speaker with iconic retro rock n roll design. 15W woofer + 2x 15W tweeter drivers. Bluetooth 5.2 with aptX codec. Multi-host connects 2 devices. 3.5mm analog input. Marshall app with Placement Compensation optimizes sound by position, Stack Mode connects multiple speakers. Classic brass bass/treble/volume knobs. Vinyl cover with iconic Marshall script logo. Dynamic Loudness auto-adjusts EQ by volume. Dimensions 350x195x185mm, 4.85kg weight. AC power only. Black or Cream color.'
WHERE Name LIKE '%Marshall%';

-- Gaming Consoles
UPDATE Products SET Description = 
    'PlayStation 5 Console - Next-gen gaming with custom AMD Zen 2 CPU 8-core 3.5GHz and RDNA 2 GPU 10.28 TFLOPS, 36 CUs. 825GB custom NVMe SSD with 5.5GB/s raw, 8-9GB/s compressed - virtually no loading. 16GB GDDR6 RAM at 448GB/s. Hardware-accelerated Ray Tracing. 4K 120fps, 8K support. Tempest 3D AudioTech. DualSense controller with haptic feedback and adaptive triggers. Game Boost for PS4 backward compatibility. 4K UHD Blu-ray. WiFi 6, Bluetooth 5.1. HDMI 2.1. USB-A x1, USB-C x1. 4.5kg weight.'
WHERE Name LIKE '%PlayStation 5%';

UPDATE Products SET Description = 
    'Xbox Series X - Powerful console with custom AMD Zen 2 CPU 8-core 3.8GHz and RDNA 2 GPU 12 TFLOPS, 52 CUs. 1TB custom NVMe SSD with Xbox Velocity Architecture for virtually no loading. 16GB GDDR6 RAM, 10GB at 560GB/s + 6GB at 336GB/s. Ray Tracing, Variable Rate Shading, Mesh Shaders. 4K 120fps, 8K support. Dolby Vision, Dolby Atmos. Quick Resume continues multiple games. Smart Delivery auto-optimizes version. Backward compatible across 4 Xbox generations. 4K UHD Blu-ray. HDMI 2.1, USB 3.1 x3. 4.45kg weight.'
WHERE Name LIKE '%Xbox Series X%';

UPDATE Products SET Description = 
    'Nintendo Switch OLED - Hybrid console with 7-inch OLED display (1280x720) vivid color, wide viewing angle. Wide adjustable kickstand. Enhanced audio with larger speakers. Dock with wired LAN port. 64GB internal storage + microSD support. 3 play modes: TV Mode (1080p via dock), Tabletop Mode, Handheld Mode. Detachable Joy-Con controllers. 4.5-9 hours battery depending on game (Zelda BOTW about 5.5 hours). USB-C charging. WiFi, Bluetooth 4.1. Nintendo Switch Online for multiplayer and classic games. 420g with Joy-Con.'
WHERE Name LIKE '%Nintendo Switch%';

-- Cameras
UPDATE Products SET Description = 
    'Canon EOS R6 Mark II - Full-frame mirrorless with 24.2MP CMOS sensor (6000x4000), DIGIC X processor. Continuous shooting: 40fps electronic, 12fps mechanical with tracking. Dual Pixel CMOS AF II with 1053 zones, 100% coverage, -6.5EV sensitivity. Subject detection: people, animals, vehicles. 6K oversampled 4K 60p internal, 4K 120p with crop. 8-stop in-body IS with coordinated IS up to 8.5 stops. Dual card slot: CFexpress Type B + SD UHS-II. 5G WiFi, Bluetooth. 3-inch vari-angle touch LCD 1.62M dots. OLED viewfinder 3.69M dots 120fps. 670g body.'
WHERE Name LIKE '%Canon EOS R6%';

UPDATE Products SET Description = 
    'Sony Alpha A7 IV (ILCE-7M4) - Full-frame mirrorless with back-illuminated Exmor R CMOS 33MP sensor (7008x4672), BIONZ XR processor. Real-time Eye AF for people, animals, birds with 759 phase-detect points, 94% coverage. 10fps continuous with tracking. 4K 60p 10-bit 4:2:2 internal, S-Cinetone. 5-axis in-body IS 5.5 stops. Dual card slot: CFexpress Type A / SD. USB-C 3.2 for data, tethering, charging, streaming. 3-inch vari-angle touch LCD 1.03M dots. OLED viewfinder 3.69M dots 120fps. 5G WiFi, Bluetooth. 658g body.'
WHERE Name LIKE '%Sony A7%';

UPDATE Products SET Description = 
    'Fujifilm X-T5 - APS-C mirrorless with X-Trans CMOS 5 HR 40.2MP sensor (7728x5152), X-Processor 5. 20 Film Simulation modes including Nostalgic Neg. 7-stop in-body IS. Phase-detect AF 425 points, subject detection. 15fps mechanical, 20fps electronic. 6.2K 30p 4:2:2 10-bit internal, 4K 60p. Compact retro-design body with top LCD, 3 dials. 3-inch 3-way tilt touch LCD 1.84M dots. OLED viewfinder 3.69M dots 120fps. Dual SD UHS-II slots. WiFi, Bluetooth. USB-C PD charging. Weather sealed. 557g body only.'
WHERE Name LIKE '%Fujifilm X-T5%';

UPDATE Products SET Description = 
    'GoPro HERO12 Black - Action camera with GP2 chip. Video: 5.3K 60fps, 4K 120fps, 2.7K 240fps. HDR video in 5.3K/4K. HyperSmooth 6.0 stabilization with AutoBoost and 360-degree Horizon Lock. 27MP photos, SuperPhoto with HDR. Waterproof to 10m (33ft) without case. 1.4-inch front LCD + 2.27-inch rear touch LCD. Max Lens Mod 2.0 support for 177-degree FOV. 10-bit color, GP-Log. Vertical capture for social media. Enduro battery with improved thermal performance for 30% longer recording. USB-C charging. WiFi, Bluetooth. 154g weight.'
WHERE Name LIKE '%GoPro%';

UPDATE Products SET Description = 
    'DJI Mini 3 Pro - Ultra-lightweight drone under 249g (no registration required in many countries). 1/1.3-inch CMOS 48MP camera, 4K 60fps HDR video, 1080p 120fps slow-mo. 3-axis gimbal with tilt -90 to +60 degrees for True Vertical Shooting. Tri-directional obstacle sensing (forward, backward, downward). Flight time up to 34 minutes (Standard battery), 47 minutes (Intelligent Flight Battery Plus). O3 video transmission 12km range. FocusTrack with ActiveTrack 4.0, Spotlight, POI. QuickShots, MasterShots, Hyperlapse, Panorama. Auto Return-to-Home. 249g weight.'
WHERE Name LIKE '%DJI Mini%';

-- Smart Home & Wearables
UPDATE Products SET Description = 
    'Apple Watch Series 9 - Smartwatch with S9 SiP chip (5.6 billion transistors), 4-core Neural Engine for on-device Siri. 41mm/45mm LTPO OLED Always-On Retina display, 2000 nits peak. Double Tap gesture for hands-free control. Precision Finding for iPhone 15. Blood Oxygen, ECG, heart rate, temperature sensing (cycle tracking). Crash Detection, Fall Detection, Emergency SOS. GPS, optional Cellular. WR50 (50m water resistant). 2nd gen Ultra Wideband chip. Carbon neutral with Sport Loop. watchOS 10. MagSafe charging. 38.7g (45mm aluminum).'
WHERE Name LIKE '%Apple Watch Series 9%';

UPDATE Products SET Description = 
    'Garmin Fenix 7 Pro Solar - Premium multisport GPS watch with Power Glass solar charging. 1.3-inch MIP display 260x260, sunlight readable, always-on. Multi-band GPS (GPS, GLONASS, Galileo) with SatIQ auto-optimizes battery. TopoActive worldwide maps, ski maps 2000+ resorts. Elevate v4 heart rate, SpO2, HRV, Training Readiness, Hill Score, Endurance Score. Built-in LED flashlight. Battery: up to 37 days smartwatch, 122 hours GPS with solar. 10ATM waterproof (100m). Offline music, Garmin Pay. Titanium or stainless steel. 73g weight.'
WHERE Name LIKE '%Garmin Fenix%';

UPDATE Products SET Description = 
    'Fitbit Charge 6 - Fitness tracker with Google integration. Color AMOLED display, always-on option. 40+ exercise modes with automatic recognition. Built-in GPS. 24/7 heart rate with Fitbit algorithm. Daily Readiness Score, Active Zone Minutes, SpO2. Sleep tracking with Sleep Profile, snore detection. Stress Management with EDA sensor. Google Maps turn-by-turn, Google Wallet tap-to-pay, YouTube Music control. 6-month Fitbit Premium included. 7-day battery, 1-hour fast charge. 50m water resistant. Aluminum case. 30g weight.'
WHERE Name LIKE '%Fitbit%';

-- Accessories & Peripherals
UPDATE Products SET Description = 
    'Logitech MX Master 3S - Professional wireless mouse with 8000 DPI Darkfield sensor tracking on any surface including glass (4mm+). MagSpeed Electromagnetic scroll wheel 90% faster, 87% more precise, scrolls 1000 lines/second. Quiet Clicks reduced 90% click noise. Thumb wheel for horizontal scroll. 7 programmable buttons. USB-C quick charge: 1 minute for 3 hours, full charge 70 days. Bluetooth + Logi Bolt receiver. Flow switches between 3 devices, cross-computer copy-paste. macOS, Windows, iPadOS, Chrome OS. 141g weight.'
WHERE Name LIKE '%Logitech MX Master%';

UPDATE Products SET Description = 
    'Razer BlackWidow V4 Pro - Mechanical gaming keyboard with Razer Green switches (clicky tactile, 50g actuation force, 1.9mm actuation point). Doubleshot ABS keycaps. Chroma RGB 16.8 million colors per-key with 33 underglow and side lighting zones. Multi-function Command Dial and 4 Media Keys. Magnetic plush wrist rest. 5-profile onboard memory. 8000Hz HyperPolling. N-key rollover. USB-A 3.0 passthrough. Basic water resistance. Cable management grooves. 1.4kg weight. Razer Synapse 3 software.'
WHERE Name LIKE '%Razer BlackWidow%';

UPDATE Products SET Description = 
    'Corsair K70 RGB Pro - Mechanical gaming keyboard with Cherry MX switches (Red/Blue/Brown/Speed available). Aircraft-grade 6000 series aluminum frame, brushed finish. CORSAIR AXON hyper-processing 8000Hz polling, 4000Hz key scanning. iCUE RGB per-key with 16.8 million colors. 8MB onboard memory for 50 profiles. 100% N-key rollover anti-ghosting. PBT double-shot keycaps (upgrade set available). Magnetic detachable palm rest. USB passthrough. Dedicated media keys with aluminum volume roller. Tournament switch disables Windows key. 1.15kg weight.'
WHERE Name LIKE '%Corsair K70%';

UPDATE Products SET Description = 
    'Samsung T7 Portable SSD 1TB - External SSD with NVMe interface via USB 3.2 Gen 2. Read speed up to 1050MB/s, write up to 1000MB/s - 9.5x faster than HDD. Optional fingerprint sensor (T7 Touch) with AES 256-bit encryption. Credit card-sized compact design 85x57x8mm, 58g weight. Dynamic Thermal Guard protects against overheating. Durable aluminum body, shock resistant up to 2m drop. USB-C to C and USB-C to A cables included. Works with PC, Mac, Android, gaming consoles. 3-year warranty. Indigo Blue, Titan Gray, or Red colors.'
WHERE Name LIKE '%Samsung T7%';

UPDATE Products SET Description = 
    'Anker 737 GaNPrime 120W - Compact charger with next-gen GaN (Gallium Nitride) technology. 3 ports: 2x USB-C 100W PD 3.0 + 1x USB-A 22.5W. PowerIQ 4.0 smart power distribution: 1 device 100W, 2 devices 100W+20W, 3 devices 60W+45W+15W. ActiveShield 2.0 checks temperature 3 million times per day. 80% smaller than regular 120W chargers. Foldable plug. Charges MacBook Pro 16-inch to 50% in 36 minutes. Works with laptops, tablets, phones. ETL/FCC certified. 187g weight.'
WHERE Name LIKE '%Anker 737%';

UPDATE Products SET Description = 
    'Anker PowerCore 26800mAh - High-capacity power bank with 26800mAh, enough to charge iPhone 15 about 6 times or MacBook Air once. 3 USB-A output ports with 6A total (3A max per port). Dual input via Micro USB + USB-C. PowerIQ and VoltageBoost auto-optimize charging for each device. MultiProtect 10-point safety system. Exclusive PowerCore Technology. High-density LG/Panasonic Li-ion cells. Recharge in 6.5 hours with 2A input. Matte finish, scratch-resistant. Dimensions 22x8x2.3cm, 495g weight. 18-month warranty.'
WHERE Name LIKE '%Anker PowerCore%';

-- Networking
UPDATE Products SET Description = 
    'TP-Link Archer AX6000 - WiFi 6 (802.11ax) router with 6000Mbps total speed (1148Mbps 2.4GHz + 4804Mbps 5GHz). 8 external antennas with Beamforming. 8-stream (4x4) MU-MIMO and OFDMA for simultaneous multi-device connections. Intel WiFi 6 chip + 1.8GHz quad-core CPU. 8 Gigabit LAN ports + 1 WAN + 2.5Gbps WAN/LAN port. 2x USB 3.0 for storage sharing and Time Machine backup. HomeCare security with antivirus, parental controls, QoS. Supports 100+ devices. OneMesh compatible. TP-Link Tether app.'
WHERE Name LIKE '%TP-Link%';

UPDATE Products SET Description = 
    'Netgear Orbi WiFi 6E RBKE963 - Tri-band mesh WiFi system: 2.4GHz + 5GHz + 6GHz (WiFi 6E). Coverage up to 9000 sq ft (3-pack). Total speed 10.8Gbps (1200+2400+4800+2400Mbps). New 6GHz band with no congestion for 4K/8K streaming, VR gaming. Dedicated quad-band backhaul between router and satellites. 10Gbps WAN/LAN port + 4x Gigabit LAN per unit. 200+ device capacity. Armor security, Circle parental controls (subscription). WiFi 6E with WPA3. OLED status display. Orbi app setup. 2.8kg per unit.'
WHERE Name LIKE '%Netgear Orbi%';

-- Monitors & Displays
UPDATE Products SET Description = 
    'LG UltraGear 27GP850-B - 27-inch gaming monitor with Nano IPS QHD panel (2560x1440) 165Hz (overclock to 180Hz). 1ms GTG response time. NVIDIA G-SYNC Compatible and AMD FreeSync Premium. HDR400, 98% DCI-P3, 135% sRGB. Nano IPS for accurate colors, wide 178-degree viewing angles. Black Stabilizer, Crosshair features. 2x HDMI 2.0, 1x DisplayPort 1.4, USB 3.0 hub. Height/Tilt/Pivot adjustable stand. Anti-glare coating. VESA 100x100. Flicker Safe, Reader Mode. OnScreen Control software.'
WHERE Name LIKE '%LG UltraGear%';

UPDATE Products SET Description = 
    'Samsung Odyssey G7 32-inch - Curved gaming monitor with 1000R curvature VA panel. 32-inch QHD (2560x1440) 240Hz, 1ms GTG response. NVIDIA G-SYNC Compatible and AMD FreeSync Premium Pro. DisplayHDR 600, 600 nits peak brightness. Quantum Dot for 125% sRGB coverage. Infinity Core Lighting RGB on back. Low Input Lag mode. 1x HDMI 2.0, 2x DisplayPort 1.4, USB hub. Height/Tilt/Swivel/Pivot adjustable stand. Flicker Free, Eye Saver Mode. VESA 100x100. Samsung Gaming Hub cloud gaming. 7.4kg weight.'
WHERE Name LIKE '%Samsung Odyssey%';

-- Generic descriptions for remaining products
UPDATE Products SET Description = 
    'Premium true wireless earbuds with high-quality drivers, active noise cancellation, ambient/transparency mode, long battery life with fast charging, IPX4/5 water resistance, microphones with noise reduction for crystal-clear calls. Stable Bluetooth connection with multipoint support.'
WHERE Description IS NULL AND (Name LIKE '%Earbuds%' OR Name LIKE '%Buds%');

UPDATE Products SET Description = 
    'Smart wearable watch with crisp AMOLED display, comprehensive health monitoring (heart rate, SpO2, sleep, stress), built-in GPS, 100+ workout modes, 5ATM water resistance, up to 14-day battery life, smart notifications and NFC payment support.'
WHERE Description IS NULL AND (Name LIKE '%Watch%' OR Name LIKE '%Wearable%');

UPDATE Products SET Description = 
    'High-speed SSD with NVMe PCIe Gen4 interface, read/write speeds up to 7000/5000 MB/s, high TBW endurance rating, quality controller and NAND flash, TRIM and S.M.A.R.T. support, 5-year warranty.'
WHERE Description IS NULL AND (Name LIKE '%SSD%' OR Name LIKE '%Storage%');

UPDATE Products SET Description = 
    'Professional gaming mouse with 25000+ DPI optical sensor, 8000Hz polling rate, mechanical switches rated for 80 million clicks, lightweight under 80g, per-zone RGB, onboard memory, programmable buttons, esports-ready performance.'
WHERE Description IS NULL AND Name LIKE '%Mouse%';

UPDATE Products SET Description = 
    'Mechanical gaming keyboard with premium switches (linear/tactile/clicky), PBT double-shot keycaps, per-key 16.8 million color RGB, CNC aluminum build quality, hot-swap sockets, N-key rollover, wired or tri-mode wireless connectivity.'
WHERE Description IS NULL AND Name LIKE '%Keyboard%';

UPDATE Products SET Description = 
    'Portable Bluetooth speaker with quality drivers, deep bass, high power output, IP67 waterproof rating, 12+ hour battery, party pairing with multiple speakers, aux-in, durable outdoor design, customizable EQ via app.'
WHERE Description IS NULL AND Name LIKE '%Speaker%';

UPDATE Products SET Description = 
    'Multi-port USB-C hub with various connectivity: HDMI 4K 60Hz, USB-A 3.0, USB-C data, SD/microSD UHS-II, Ethernet RJ45, 100W Power Delivery pass-through. Aluminum body for heat dissipation, compact and portable design.'
WHERE Description IS NULL AND Name LIKE '%Hub%';

UPDATE Products SET Description = 
    'HD/4K webcam with quality sensor, fast autofocus, stereo microphones with noise cancellation, 90-degree wide angle, HDR, low-light correction, privacy shutter, USB-C connectivity, compatible with Zoom/Teams/Skype.'
WHERE Description IS NULL AND Name LIKE '%Webcam%';

UPDATE Products SET Description = 
    'High-capacity power bank with fast charging technology (PD/QC), multiple output ports, LED capacity indicator, comprehensive protection circuits, premium aluminum body, compact and lightweight design.'
WHERE Description IS NULL AND Name LIKE '%Power Bank%';

UPDATE Products SET Description = 
    'Premium over-ear noise-cancelling headphones with active ANC, 40mm+ quality drivers, Hi-Res codec support (LDAC/aptX HD), 30+ hour battery, comfortable memory foam ear cushions, foldable portable design, multipoint Bluetooth, customizable EQ via app.'
WHERE Description IS NULL AND Name LIKE '%Headphone%';

-- Final catch-all with professional English description
UPDATE Products SET Description = 
    'Premium electronics product with high-quality build materials, powerful performance, modern ergonomic design. Full manufacturer warranty, technical support, and flexible return policy. Perfect for users who demand quality and excellent user experience.'
WHERE Description IS NULL;

PRINT 'Product descriptions updated with professional detailed specs.';
