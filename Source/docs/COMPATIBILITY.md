# Reported camera compatibility

[Product overview](https://camera-control-studio.briankristensen.dk/?lang=en)

Each entry describes one tested combination. The Windows driver, camera firmware and video app can change which controls work. Test the features you need with your own setup.

| Camera | Video app | Reported result |
| --- | --- | --- |
| Logitech BRIO | Zoom Workplace | In a report using Camera Control Studio 0.7.0-beta.8, the expected framing returned after disabling Zoom’s Efficiency Mode and restarting Zoom. The exact camera model variant and the driver, firmware and Zoom versions were not recorded. [Report and troubleshooting steps](en/TROUBLESHOOTING.md#limited-field-of-view-in-zoom-workplace) |
| Integrated Camera (USB VID 13D3, PID 56BC) | Camera Control Studio 1.1.5 preview and Windows Camera on Windows 11 build 26300.9974 | Live preview worked and the app recalled a saved pan position while the preview was open. Camera Control Studio still showed video when Windows Camera was open. The camera did not return to its reported minimum zoom on request, with the preview open or closed. [Troubleshooting](en/TROUBLESHOOTING.md#camera-preview) |

[Test your setup and share what works](en/HARDWARE-TEST.md) · [Test dit kamera og fortæl, hvad der virker](da/HARDWARE-TEST.md)
