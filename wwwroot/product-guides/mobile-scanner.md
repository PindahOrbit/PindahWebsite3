# Phone barcode scanning (offline)

The old cloud SignalR `/mobile-scanner` flow has been removed.

Use **PindahPrint** offline LAN scanning instead:

1. Install and run PindahPrint on the Windows till PC.
2. Open **Barcode Scanning** in the agent admin UI.
3. Enable scanning + LAN HTTPS, restart the agent.
4. Install the local CA on the Android phone, then pair with the QR code.
5. Keep the ERP open on the PC — scans arrive over localhost SSE (`PindahScanAgentService`).

See `Operations.POSBridge/docs/barcode-scanning.md` for full setup and acceptance testing.
