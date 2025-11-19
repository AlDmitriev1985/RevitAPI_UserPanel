using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using AW = Autodesk.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;


namespace RevitAPI_UserPanel
{
    [Transaction(TransactionMode.Manual)]
    public class App : IExternalApplication
    {
        // Путь к текущей сборке (для иконок и команд)
        private static string AssemblyPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
        private UIControlledApplication _uiApp;
        private const string tabName = "Моя Вкладка";
        private bool _tabCreated = false;

        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                _uiApp = application;

                // Подписываемся на события
                application.ViewActivated += OnViewActivated;
                application.ControlledApplication.DocumentOpened += OnDocumentOpened;
                application.ControlledApplication.DocumentClosing += OnDocumentClosing;

                CreateTab();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Ошибка", ex.Message);
                return Result.Failed;
            }
        }

        // Создание вкладки и панели
        private void CreateTab()
        {
            try
            {
                if (true)
                {
                    _uiApp.CreateRibbonTab(tabName);
                    var panel = _uiApp.CreateRibbonPanel(tabName, "Моя Панель");

                    var assembly = System.Reflection.Assembly.GetExecutingAssembly().Location;

                    PushButtonData btn1 = new PushButtonData(
                            "AddFamilyParam",
                            " Добавить\nпараметр",
                            @"C:\Users\a.dmitriev\AppData\Roaming\Autodesk\Revit\Addins\2024\User1\RevitAPI_AddFamilyParameters.dll", // ← УКАЖИ СВОЙ ПУТЬ
                            "RevitAPI_AddFamilyParameters.Program");
                    btn1.ToolTip = "Добаление параметров в семейство";
                    //btn1.LargeImage = Properties.Resources.AutoSynchronize as BitmapImage;
                    //btn1.
                    //var btn1 = new PushButtonData("DynHello", "Привет!\nСемейство", assembly, "DynamicFamilyTab.CmdHello")
                    //{
                    //    ToolTip = "Динамическая кнопка — работает только в .rfa",
                    //    LargeImage = LoadImage("DynamicFamilyTab.icons.hello_32.png"),
                    //    Image = LoadImage("DynamicFamilyTab.icons.hello_16.png")
                    //};

                    panel.AddItem(btn1);

                    _tabCreated = true; 
                }
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Ошибка создания вкладки", ex.Message);
            }
        }

        // Удаление вкладки
        private void RefreshTabEnabled(bool IsFamily)
        {
            try
            {
                foreach (var item in AW.ComponentManager.Ribbon.Tabs)
                {
                    if (item.AutomationName == tabName)
                    {
                        item.IsVisible = IsFamily;
                        break;
                    }
                }
            }
            catch { }






            //try
            //{
            //    var panelsInTab = _uiApp.GetRibbonPanels(tabName);


            //    if (panelsInTab != null)
            //    {
            //        foreach(var tab in panelsInTab)
            //        {
            //            tab.Enabled = IsFamily;
            //        }
            //    }
                
            //}
            //catch { }
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            // Здесь можно очистить ресурсы, если нужно
            return Result.Succeeded;
        }

        // === Обработчики событий ===
        private void OnViewActivated(object sender, ViewActivatedEventArgs e)
        {
            CheckAndUpdateTabVisibility(e.Document);
        }

        private void OnDocumentOpened(object sender, Autodesk.Revit.DB.Events.DocumentOpenedEventArgs e)
        {
            CheckAndUpdateTabVisibility(e.Document);
        }

        private void OnDocumentClosing(object sender, Autodesk.Revit.DB.Events.DocumentClosingEventArgs e)
        {
            // При закрытии последнего семейства — скроем вкладку
            CheckAndUpdateTabVisibility(e.Document);
        }

        // Основная логика: показать/скрыть вкладку
        private void CheckAndUpdateTabVisibility(Document doc)
        {
            bool isFamily = doc != null && doc.IsFamilyDocument;
            RefreshTabEnabled(isFamily);
        }

        // Вспомогательная функция для конвертации Bitmap в BitmapImage
        //private BitmapImage BitmapToImageSource(System.Drawing.Bitmap bmp)
        //{
        //    using (var memory = new System.IO.MemoryStream())
        //    {
        //        bmp.Save(memory, System.Drawing.Imaging.ImageFormat.Png);
        //        memory.Position = 0;
        //        BitmapImage bitmapImage = new BitmapImage();
        //        bitmapImage.BeginInit();
        //        bitmapImage.StreamSource = memory;
        //        bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
        //        bitmapImage.EndInit();
        //        return bitmapImage;
        //    }
        //}


        //public Result OnStartup(UIControlledApplication app)
        //{

        //    RibbonPanel panel = app.CreateRibbonPanel("Управление", "Мои инструменты");

        //    PushButtonData pb = new PushButtonData(
        //        "AddFamilyParam",
        //        " Добавить\nпараметр",
        //        @"C:\Users\a.dmitriev\AppData\Roaming\Autodesk\Revit\Addins\2024\User1\RevitAPI_AddFamilyParameters.dll", // ← УКАЖИ СВОЙ ПУТЬ
        //        "RevitAPI_AddFamilyParameters.Program");

        //    pb.ToolTip = "Добавляет пользовательский параметр в открытое семейство";
        //    //pb.LargeImage = Properties.Resources.Icon32; // опционально: иконка 32x32

        //    panel.AddItem(pb);
        //    return Result.Succeeded;
        //}

        //public Result OnShutdown(UIControlledApplication app)
        //{
        //    return Result.Succeeded;
        //}
    }
}
