## Windows drive BitLocker fix

Download **PSeeSetup-1.2.8.zip**, extract the whole folder and launch the top-level **PSeeSetup.exe**. The launcher selects x64 or ARM64. Close any earlier version first.

- PSeeSetup checks only the drive containing the running Windows installation, including after restarts. A secondary drive such as S: can no longer block setup when BitLocker cannot open it.
- PSeeSetup refuses to start decryption when the Windows drive's encryption state is unknown.
- On launch, PSeeSetup clears pending BitLocker preparation from older versions. Start a new setup run if upgrading from 1.2.7.

**Before running**, back up important files. This unsigned prerelease requires administrator access and a fully decrypted Windows drive. Setup permanently disables UAC and can restart Windows automatically. The fix still needs confirmation on the affected hardware.
