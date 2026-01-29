using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using МаксимовАлюлинНовиков.Model;

namespace МаксимовАлюлинНовиков
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        static public OfficeAssetManagementEntities context = new OfficeAssetManagementEntities();
        static public Assets currentAssets { get; set; }
    }
}
