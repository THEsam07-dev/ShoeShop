using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using ShoeShop.DataBase;

namespace ShoeShop
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ShoeStoreEntities Context { get; } = new ShoeStoreEntities();
        public static Users CurrentUser = null;
    }
}
