using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows;
using System.Windows.Media.Imaging;
using System;
using System.IO;
using Pizza_Bushuev.Classes;

namespace Pizza_Bushuev.Layouts
{
    public partial class Main : Page
    {
        public List<Classes.Dish> dishs = new List<Classes.Dish>();
        public Main()
        {
            InitializeComponent();
            dishs.Add(new Dish()
            {
                img = "img-1.png",
                name = "Сливочная",
                description = "Пицца - итальянское национальное блюдо в виде круглой открытой дрожжевой лепёшки",
                ingredients = new List<Ingredient>() { 
                    new Ingredient() {
                        name = "Соус кунжутный"
                    },
                    new Ingredient() {
                        name = "Сыр Моцаррела"
                    },
                    new Ingredient() {
                        name = "Помидоры"
                    }
                },
                sizes = new List<Sizes>()
                {
                    new Sizes { size = 25, price = 380, wes = 530 },
                    new Sizes { size = 30, price = 760, wes = 560 },
                    new Sizes { size = 40, price = 1210, wes = 730 },
                }
            });
            CreatePizza();
        }
        public void CreatePizza()
        {
            for (int c = 0; c < dishs.Count; c++)
            {
                var bc = new BrushConverter();
                Grid global = new Grid()
                {
                    Height = 100,
                    Background = (Brush)bc.ConvertFrom("#FFECECEC")
                };
                Image image = new Image()
                {
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                    Width = 50,
                    Height = 50,
                    Margin = new Thickness(10),
                };
                if (File.Exists(MainWindow.localPath + "/image/dish/" + dishs[c].img))
                    image.Source = new BitmapImage(new Uri(MainWindow.localPath + "/image/dish/" + dishs[c].img));
                else
                    image.Source = new BitmapImage(new Uri(MainWindow.localPath + "/image/icon.png"));
                Label lName = new Label()
                {
                    Content = dishs[c].name,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(65, 0, 0, 0),
                    FontWeight = FontWeights.Bold
                };
                TextBlock description = new TextBlock()
                {
                    Text = dishs[c].description,
                    HorizontalAlignment = HorizontalAlignment.Left, 
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(65, 20, 0, 0),
                    Height = 20
                };
                string sIngridient = "";
                foreach(Ingredient iIngredient in dishs[c].ingredients)
                {
                    sIngridient += iIngredient.name + ", ";
                }
                TextBlock ingridient = new TextBlock()
                {
                    Text = "Состав: " + sIngridient,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(65, 40, 0, 0),
                    Height = 20
                };
                Button minus = new Button()
                {
                    Content = "-",
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    Margin = new Thickness(0, 0, 105, 10),
                    Width = 19,
                    Tag = c
                };
                Button plus = new Button()
                {
                    Content = "+",
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    Margin = new Thickness(0, 0, 10, 10),
                    Width = 19,
                    Tag = c
                };
                TextBox count = new TextBox()
                {
                    Text = "0",
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 0, 35, 10),
                    Width = 65,
                    Height = 19
                };
                Label price = new Label()
                {
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    Margin = new Thickness(65, 0, 0, 10),
                    Content = "Цена: " + dishs[c].sizes[dishs[c].activeSize].price + " р."
                };
                Label wes = new Label()
                {
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    Margin = new Thickness(235, 0, 0, 10),
                    Content = "Вес: " + dishs[c].sizes[dishs[c].activeSize].wes + " гр."
                };
                Button button1 = new Button()
                {
                    Content = dishs[c].sizes[0].size + " см.",
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(0, 10, 110, 0),
                    Width = 45,
                    Tag = c,
                    Background = Brushes.White,
                    Foreground = (Brush)bc.ConvertFrom("#FFDD3333")
                };
                Button button2 = new Button()
                {
                    Content = dishs[c].sizes[1].size + " см.",
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(0, 10, 60, 0),
                    Tag = c,
                    Width = 45,
                };
                Button button3 = new Button()
                {
                    Content = dishs[c].sizes[2].size + " см.",
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(0, 10, 10, 0),
                    Tag = c,
                    Width = 45,
                };
                CheckBox select = new CheckBox()
                {
                    Content = "Выбрать",
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    Margin = new Thickness(0, 0, 130, 10),
                    Tag = c,
                };
                button1.Click += delegate {
                    int index = int.Parse(button1.Tag.ToString());
                    price.Content = "Цена: " + dishs[index].sizes[0].price + " р.";
                    wes.Content = "Вес: " + dishs[index].sizes[0].wes + " гр.";
                    button1.Background = Brushes.White;
                    button1.Foreground = (Brush)bc.ConvertFrom("#FFDD3333");
                    button2.Background = (Brush)bc.ConvertFrom("#FFDD3333");
                    button2.Foreground = Brushes.White;
                    button3.Background = (Brush)bc.ConvertFrom("#FFDD3333");
                    button3.Foreground = Brushes.White;
                    dishs[index].activeSize = 0;
                    count.Text = dishs[index].sizes[0].countOrder.ToString();
                    select.IsChecked = dishs[index].sizes[0].orders;
                };
                button2.Click += delegate {
                    int index = int.Parse(button2.Tag.ToString());
                    price.Content = "Цена: " + dishs[index].sizes[1].price + " р.";
                    wes.Content = "Вес: " + dishs[index].sizes[1].wes + " гр.";
                    button2.Background = Brushes.White;
                    button2.Foreground = (Brush)bc.ConvertFrom("#FFDD3333");
                    button1.Background = (Brush)bc.ConvertFrom("#FFDD3333");
                    button1.Foreground = Brushes.White;
                    button3.Background = (Brush)bc.ConvertFrom("#FFDD3333");
                    button3.Foreground = Brushes.White;
                    dishs[index].activeSize = 1;
                    count.Text = dishs[index].sizes[1].countOrder.ToString();
                    select.IsChecked = dishs[index].sizes[1].orders;
                };
                button3.Click += delegate {
                    int index = int.Parse(button3.Tag.ToString());
                    price.Content = "Цена: " + dishs[index].sizes[2].price + " р.";
                    wes.Content = "Вес: " + dishs[index].sizes[2].wes + " гр.";
                    button3.Background = Brushes.White;
                    button3.Foreground = (Brush)bc.ConvertFrom("#FFDD3333");
                    button1.Background = (Brush)bc.ConvertFrom("#FFDD3333");
                    button1.Foreground = Brushes.White;
                    button2.Background = (Brush)bc.ConvertFrom("#FFDD3333");
                    button2.Foreground = Brushes.White;
                    dishs[index].activeSize = 2;
                    count.Text = dishs[index].sizes[2].countOrder.ToString();
                    select.IsChecked = dishs[index].sizes[2].orders;
                };
                minus.Click += delegate
                {
                    if(count.Text != "")
                    {
                        if(int.Parse(count.Text) > 0)
                        {
                            count.Text = (int.Parse(count.Text) - 1).ToString();
                            int index = int.Parse(minus.Tag.ToString());
                            dishs[index].sizes[dishs[index].activeSize].countOrder = int.Parse(count.Text);
                        }
                    }
                };
                plus.Click += delegate
                {
                    if (count.Text != "")
                    {
                        if (int.Parse(count.Text) < 15)
                        {
                            count.Text = (int.Parse(count.Text) + 1).ToString();
                            int index = int.Parse(plus.Tag.ToString());
                            dishs[index].sizes[dishs[index].activeSize].countOrder = int.Parse(count.Text);
                        }
                    }
                };
                select.Click += delegate
                {
                    int index = int.Parse(select.Tag.ToString());
                    dishs[index].sizes[dishs[index].activeSize].orders = (bool)select.IsChecked;
                };
                global.Children.Add(image);
                global.Children.Add(lName);
                global.Children.Add(description);
                global.Children.Add(ingridient);
                global.Children.Add(minus);
                global.Children.Add(count);
                global.Children.Add(plus);
                global.Children.Add(price);
                global.Children.Add(wes);
                global.Children.Add(button1);
                global.Children.Add(button2);
                global.Children.Add(button3);
                global.Children.Add(select);
                parrent.Children.Add(global);
            }
        }
    }
}
