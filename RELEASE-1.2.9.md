## Classic context menu

When selected, PSeeSetup applies the current user's classic menu setting after the restore point attempt and before the first setup restart. It checks the registry value immediately and again at completion. If setup did not restart Windows, sign out and back in. Some Windows builds may ignore this setting. Shift + right-click on a file opens the full menu.

## Snap windows

Both options start unchecked under **Tweaks → Windows behavior**. Select **Hide top Snap bar** alone to hide the layout picker when dragging a window to the top edge. **Disable Snap windows** also disables other snapping features and takes precedence if both are selected. Leaving both unchecked preserves existing settings, including changes from earlier runs. Sign out and back in if the bar still appears.

## Optional computer name

Extract PSeeSetup-1.2.9.zip and open the top-level PSeeSetup.exe. Enter a name on the Applications tab or leave it blank to keep the current name. Setup requests the rename before installing apps, reuses the next restart when possible and verifies the result after sign-in.

Finish any earlier setup run before starting this version. Back up important files. This unsigned prerelease requires a fully decrypted Windows drive, permanently disables UAC and can restart Windows automatically.
