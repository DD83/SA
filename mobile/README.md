# SA – app mobile (Flutter)

App per le squadre operative, Android e iOS. Sostituisce la vecchia app SAMobile (`legacy/SAMobile`).

## Cosa serve sul Mac
- Flutter: `brew install --cask flutter`, poi `flutter doctor`
- Android Studio (per SDK ed emulatore Android)
- Xcode dall'App Store (per simulatore iOS e pubblicazione Apple) + `sudo gem install cocoapods` o `brew install cocoapods`

## Avvio
Con l'API in esecuzione sul Mac (vedi README principale):

```bash
cd mobile
flutter pub get
flutter run                                   # usa l'API locale
flutter run --dart-define=API_URL=https://...  # usa un'API remota
```

## Test
```bash
flutter test
```

## Pubblicazione
- **Android**: l'`applicationId` è `com.org.sappPT`, lo stesso della vecchia app, così si può aggiornare l'app già sul Play Store. Per farlo serve la vecchia chiave di firma `android.jks`, che **non** è nel repository: tienila al sicuro.
- **iOS**: il bundle id è `com.org.sapp`; serve un account Apple Developer.
