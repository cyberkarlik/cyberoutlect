using System.Globalization;
using Microsoft.Win32;

namespace Zvuk {
    static class L {
        public static bool English;
        const string Settings=@"Software\ZvukTray";
        public static void Load() {
            using(var key=Registry.CurrentUser.OpenSubKey(Settings)) {
                string saved=key==null?null:key.GetValue("Language") as string;
                English=saved=="en" || (saved!="ru" && CultureInfo.CurrentUICulture.TwoLetterISOLanguageName!="ru");
            }
        }
        public static void Toggle() {
            using(var key=Registry.CurrentUser.CreateSubKey(Settings))
                key.SetValue("Language",English?"ru":"en");
            English=!English;
        }
        public static string Other { get {return English?"Русский":"English";} }
        public static string EndQuote { get {return English?"”.":"».";} }
        public static string Follow { get {return English?"Follow Windows":"Как в Windows";} }
        public static string Custom { get {return English?"Custom palette…":"Своя палитра…";} }
        public static string Picker { get {return English?"Color picker":"Палитра цветов";} }
        public static string Editor { get {return English?"Custom palette":"Своя палитра";} }
        public static string Accent { get {return English?"Accent":"Акцент";} }
        public static string Background { get {return English?"Background":"Фон";} }
        public static string Cards { get {return English?"Cards":"Карточки";} }
        public static string Text { get {return English?"Text":"Текст";} }
        public static string Hex { get {return English?"HEX color":"Цвет в формате HEX";} }
        public static string Invalid { get {return English?"Enter six digits from 0 to F":"Введите 6 цифр от 0 до F";} }
        public static string Reset { get {return English?"Reset":"Сбросить";} }
        public static string Cancel { get {return English?"Cancel":"Отмена";} }
        public static string Save { get {return English?"Save":"Сохранить";} }
        public static string Contrast { get {return English?"Low text contrast":"Текст сливается с фоном";} }
        public static string AccentContrast { get {return English?"Low accent contrast":"Низкий контраст акцента";} }
        public static string Preview { get {return English?"Preview":"Предпросмотр";} }
        public static string Phones { get {return English?"Headphones":"Наушники";} }
        public static string Output { get {return English?"Audio output":"Вывод звука";} }
        public static string Dark { get {return English?"Dark":"Тёмная";} }
        public static string Light { get {return English?"Light":"Светлая";} }
        public static string Purple { get {return English?"Purple":"Фиолетовая";} }
        public static string Mono { get {return English?"Monochrome":"Монохромная";} }
        public static string Restore { get {return English?"Restore":"Вернуть";} }
        public static string RenameTitle { get {return English?"Rename device":"Переименовать устройство";} }
        public static string MenuName { get {return English?"Display name":"Название в меню";} }
        public static string DeviceName { get {return English?"Device name":"Название устройства";} }
        public static string LocalName { get {return English?"Only the name in this app will change.":"Название изменится только в этом приложении.";} }
        public static string Actions { get {return English?"Device actions":"Действия с устройством";} }
        public static string Rename { get {return English?"Rename":"Переименовать";} }
        public static string Hide { get {return English?"Hide from list":"Скрыть из списка";} }
        public static string ColorTheme { get {return English?"Color theme":"Цветовая тема";} }
        public static string Selected { get {return English?", selected":", выбрана";} }
        public static string Devices { get {return English?"Hidden devices":"Скрытые устройства";} }
        public static string RestoreHint { get {return English?"Restoring a device keeps the current output.":"Возврат в список не переключает звук.";} }
        public static string Disconnected { get {return English?"Disconnected":"Не подключено";} }
        public static string Connected { get {return English?"Connected":"Подключено";} }
        public static string RestoreItem { get {return English?"Restore ":"Вернуть ";} }
        public static string RestoreAll { get {return English?"Restore all":"Вернуть все";} }
        public static string Done { get {return English?"Done":"Готово";} }
        public static string WindowName { get {return English?"cyberoutlect — audio output":"cyberoutlect — выбор устройства";} }
        public static string Theme { get {return English?"Theme":"Тема";} }
        public static string Hidden { get {return English?"Hidden  ·  ":"Скрытые  ·  ";} }
        public static string HiddenHint { get {return English?"Current output hidden. Audio unchanged.":"Текущий выход скрыт. Звук не изменён.";} }
        public static string Hint { get {return English?"Right-click a device to rename or hide it":"ПКМ по устройству — переименовать или скрыть";} }
        public static string Default { get {return English?", default output":", основной выход";} }
        public static string Muted { get {return English?", muted":", звук выключен";} }
        public static string Tip { get {return English?"\nRight-click for options or press F2 to rename":"\nПКМ — действия, F2 — переименовать";} }
        public static string AllHidden { get {return English?"All outputs hidden. Click Hidden to restore.":"Все выходы скрыты. Нажмите «Скрытые».";} }
        public static string NoDevices { get {return English?"No devices connected":"Нет подключённых устройств";} }
        public static string Undo { get {return English?"Undo last switch":"Отменить последнее переключение";} }
        public static string Auto { get {return English?"Start with Windows":"Запускать с Windows";} }
        public static string Startup { get {return English?"Startup":"Автозапуск";} }
        public static string Exit { get {return English?"Quit":"Выход";} }
        public static string Cable { get {return English?"Wired":"Кабель";} }
        public static string Digital { get {return English?"Digital output":"Цифровой выход";} }
        public static string Speakers { get {return English?"Speakers":"Динамики";} }
        public static string TrayTip { get {return English?"cyberoutlect — choose audio output":"cyberoutlect — выбрать устройство";} }
        public static string Unavailable { get {return English?"Some devices are unavailable. Check your sound settings.":"Не все устройства доступны. Проверьте настройки звука.";} }
        public static string Removed { get {return English?"Device disconnected. Reopen the output list.":"Устройство отключено. Откройте список заново.";} }
        public static string Check { get {return English?"Could not check audio on “":"Не удалось проверить звук на устройстве «";} }
        public static string Failed { get {return English?"Windows did not confirm the output change.":"Windows не подтвердила выбор устройства.";} }
        public static string Restored { get {return English?"\nPrevious settings restored.":"\nПрежние настройки восстановлены.";} }
        public static string CheckVolume { get {return English?"\nCheck the output and volume in Windows Settings.":"\nПроверьте выход и громкость в параметрах Windows.";} }
    }
}
