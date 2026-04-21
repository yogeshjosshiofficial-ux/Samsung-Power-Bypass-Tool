# Samsung Galaxy Power Bypass Tool V2.1 🎮⚡

A powerful, lightweight Windows GUI utility designed to maximize gaming performance on Samsung Galaxy devices. It allows you to easily force-enable **Power Bypass (Pause USB Power Delivery)** and disable **GOS (Game Optimizing Service)** via ADB without root access.

![License](https://img.shields.io/badge/license-MIT-blue.svg)
![Platform](https://img.shields.io/badge/platform-Windows-lightgrey.svg)
![Version](https://img.shields.io/badge/version-2.1-success.svg)

## 🌟 Why Use This Tool?
When gaming while plugged in, phones generate massive amounts of heat as the battery charges and discharges simultaneously. 
By enabling **Power Bypass**, the charger powers your phone's motherboard *directly* (pausing battery charging at ~20%). This drastically reduces device temperature, prevents thermal throttling, and preserves battery health. Disabling **GOS** further unlocks your CPU/GPU's maximum potential.

## ✨ Features
- **1-Click Full Boost:** Enable Power Bypass and disable GOS + Game Launcher instantly.
- **1-Click Restore:** Revert everything back to normal factory defaults safely.
- **No Root Required:** Uses standard ADB commands.
- **Modern UI:** Clean, responsive Material Design interface.
- **Granular Control:** Individual toggles for GOS, Game Tools, and Power Bypass.

## 📥 Download
Download the latest compiled version from the [Releases section](https://github.com/yogeshjosshiofficial-ux/Samsung-Power-Bypass-Tool/releases/tag/v2.1).

## 🚀 How to Use
1. Extract the downloaded ZIP file. **(Ensure the `adb` folder remains in the same directory as the `.exe`)**.
2. On your Samsung phone, go to Settings > Developer Options and enable **USB Debugging**.
3. Connect your phone to your PC via USB.
4. Run `SamsungPowerBypass.exe`.
5. Click **FULL GAMING BOOST** and approve the ADB prompt on your phone screen if it appears.
6. When you are done gaming, simply click **RESTORE DEFAULTS** to resume normal charging.

## ⚠️ Important Notes
* **Charge Limit Notice:** When Power Bypass is active, your battery will charge up to roughly 20% and then stop. This is normal behavior.
* **Compatibility:** Not all Samsung devices support the hardware-level "Pause USB Power Delivery" feature (e.g., some S21 FE models). If your device does not support it, the tool will notify you in the logs.

## 👨‍💻 Credits
* Developed & UI Designed by: [GSMYOGESH](https://gsmyogesh.com)

## 📝 License
This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
