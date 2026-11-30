using Pizza_Kanashevich.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace Pizza_Kanashevich.Layouts
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Page
    {
        public MainWindow mainWindow;
        public List<Dish> dishs = new List<Dish>();
        public Main(MainWindow _mainWindow)
        {
            InitializeComponent();
            mainWindow = _mainWindow;

            Dish newDish = new Dish();
            newDish.img = "img-1";
            newDish.name = "Сливочная";
            newDish.description = "Пицца - итальянское национальное блюдо в виде круглой открытой дрожжевой лепёшки";
            Dish.Ingredient newIngredient = new Dish.Ingredient();
            newIngredient.name = "соус «Кунжутный»";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "сыр «Моцарелла»";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "сыр «Моцарелла» мягкий";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "помидоры";
            newDish.ingredients.Add(newIngredient);

            Dish.Sizes newSize = new Dish.Sizes();
            newSize.size = 23;
            newSize.price = 380;
            newSize.wes = 530;
            newDish.sizes.Add(newSize);

            newSize = new Dish.Sizes();
            newSize.size = 30;
            newSize.price = 760;
            newSize.wes = 560;
            newDish.sizes.Add(newSize);

            newSize = new Dish.Sizes();
            newSize.size = 40;
            newSize.price = 1210;
            newSize.wes = 730;
            newDish.sizes.Add(newSize);

            dishs.Add(newDish);

            newDish = new Dish();
            newDish.img = "img-2";
            newDish.name = "Пепперони";
            newDish.description = "Классическая острая пицца с пикантной колбасой пепперони и тянущимся сыром";

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "томатный соус";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "сыр «Моцарелла»";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "колбаса «Пепперони»";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "орегано";
            newDish.ingredients.Add(newIngredient);

            newSize = new Dish.Sizes();
            newSize.size = 23;
            newSize.price = 444;
            newSize.wes = 490;
            newDish.sizes.Add(newSize);

            newSize = new Dish.Sizes();
            newSize.size = 30;
            newSize.price = 777;
            newSize.wes = 540;
            newDish.sizes.Add(newSize);

            newSize = new Dish.Sizes();
            newSize.size = 40;
            newSize.price = 1222;
            newSize.wes = 710;
            newDish.sizes.Add(newSize);

            dishs.Add(newDish);

            newDish = new Dish();
            newDish.img = "img-3";
            newDish.name = "Маргарита";
            newDish.description = "Традиционная неаполитанская пицца с сочными томатами, моцареллой и базиликом";

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "томатный соус";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "сыр «Моцарелла»";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "помидоры";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "свежий базилик";
            newDish.ingredients.Add(newIngredient);

            newSize = new Dish.Sizes();
            newSize.size = 23;
            newSize.price = 355;
            newSize.wes = 480;
            newDish.sizes.Add(newSize);

            newSize = new Dish.Sizes();
            newSize.size = 30;
            newSize.price = 666;
            newSize.wes = 530;
            newDish.sizes.Add(newSize);

            newSize = new Dish.Sizes();
            newSize.size = 40;
            newSize.price = 1111;
            newSize.wes = 690;
            newDish.sizes.Add(newSize);

            dishs.Add(newDish);

            newDish = new Dish();
            newDish.img = "img-4";
            newDish.name = "Четыре сыра";
            newDish.description = "Насыщенная сырная пицца на сливочной основе с сочетанием четырёх видов сыра";

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "сливочный соус";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "сыр «Моцарелла»";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "сыр «Пармезан»";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "сыр «Чеддер»";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "сыр «Дорблю»";
            newDish.ingredients.Add(newIngredient);

            newSize = new Dish.Sizes();
            newSize.size = 23;
            newSize.price = 444;
            newSize.wes = 510;
            newDish.sizes.Add(newSize);

            newSize = new Dish.Sizes();
            newSize.size = 30;
            newSize.price = 888;
            newSize.wes = 570;
            newDish.sizes.Add(newSize);

            newSize = new Dish.Sizes();
            newSize.size = 40;
            newSize.price = 1323;
            newSize.wes = 740;
            newDish.sizes.Add(newSize);

            dishs.Add(newDish);

            newDish = new Dish();
            newDish.img = "img-5";
            newDish.name = "Гавайская";
            newDish.description = "Нежная пицца с сочным куриным филе, сладкими ананасами и сливочным сыром";

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "сливочный соус";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "сыр «Моцарелла»";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "куриное филе";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "ананасы";
            newDish.ingredients.Add(newIngredient);

            newSize = new Dish.Sizes();
            newSize.size = 23;
            newSize.price = 444;
            newSize.wes = 520;
            newDish.sizes.Add(newSize);

            newSize = new Dish.Sizes();
            newSize.size = 30;
            newSize.price = 555;
            newSize.wes = 580;
            newDish.sizes.Add(newSize);

            newSize = new Dish.Sizes();
            newSize.size = 40;
            newSize.price = 1222;
            newSize.wes = 750;
            newDish.sizes.Add(newSize);

            dishs.Add(newDish);


            newDish = new Dish();
            newDish.img = "img-6";
            newDish.name = "Мясная";
            newDish.description = "Сытная пицца с охотничьими колбасками, беконом, ветчиной и томатным соусом";

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "томатный соус";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "сыр «Моцарелла»";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "ветчина";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "бекон";
            newDish.ingredients.Add(newIngredient);

            newIngredient = new Dish.Ingredient();
            newIngredient.name = "охотничьи колбаски";
            newDish.ingredients.Add(newIngredient);

            newSize = new Dish.Sizes();
            newSize.size = 23;
            newSize.price = 480;
            newSize.wes = 550;
            newDish.sizes.Add(newSize);

            newSize = new Dish.Sizes();
            newSize.size = 30;
            newSize.price = 890;
            newSize.wes = 610;
            newDish.sizes.Add(newSize);

            newSize = new Dish.Sizes();
            newSize.size = 40;
            newSize.price = 1390;
            newSize.wes = 790;
            newDish.sizes.Add(newSize);

            dishs.Add(newDish);
            CreatePizza();

        }
        public void CreatePizza()
        {
            for (int i = 0; i < dishs.Count; i++) 
            {
                var bc = new BrushConverter(); 

                Grid global = new Grid(); 
                global.Height = 100; 
                global.Background = (Brush)bc.ConvertFrom("#FFECECEC"); // указываем цвет
                if (i > 0) global.Margin = new Thickness(0, 10, 0, 0); // задаём отступы

                Image logo = new Image(); // создаём изображение
                if (File.Exists(mainWindow.localPath + @"\image\dish\" + dishs[i].img + ".png")) // проверяем существует ли файл
                    logo.Source = new BitmapImage(new Uri(mainWindow.localPath + @"\image\dish\" + dishs[i].img + ".png")); // указываем картинку
                else
                    logo.Source = new BitmapImage(new Uri(mainWindow.localPath + @"\image\icon.png")); // указываем картинку

                logo.HorizontalAlignment = System.Windows.HorizontalAlignment.Left; // задаём привязку по горизонтали
                logo.Height = 50; // устанавливаем высоту
                logo.Margin = new Thickness(10, 10, 0, -10); // устанавливаем отступы
                logo.VerticalAlignment = System.Windows.VerticalAlignment.Top; // устанавливаем привязку по вертикали
                logo.Width = 50; // устанавливаем ширину
                global.Children.Add(logo); // добавляем в элемент Grid

                Label name = new Label(); // создаём текст
                name.Content = dishs[i].name; // устанавливаем наименование
                name.HorizontalAlignment = System.Windows.HorizontalAlignment.Left; // устанавливаем привязку по горизонтали
                name.VerticalAlignment = System.Windows.VerticalAlignment.Top; // устанавливаем привязку по вертикали
                name.Margin = new Thickness(65, 0, 0, 0); // устанавливаем отступы
                name.FontWeight = FontWeights.Bold; // задаём толщину текста
                global.Children.Add(name); // добавляем в элемент Grid

                Label description = new Label(); // создаём текст
                description.Content = dishs[i].description; // устанавливаем описание
                description.HorizontalAlignment = System.Windows.HorizontalAlignment.Left; // устанавливаем привязку по горизонтали
                description.VerticalAlignment = System.Windows.VerticalAlignment.Top; // устанавливаем привязку по вертикали
                description.Margin = new Thickness(65, 20, 0, 0); // устанавливаем отступы
                global.Children.Add(description); // добавляем в элемент Grid

                if (dishs[i].ingredients.Count != 0) // если ингредиенты блюда существуют
                {
                    Label ingredient = new Label(); // создаём текст
                    string str_ingredient = ""; // собираем ингридиенты
                    for (int j = 0; j < dishs[i].ingredients.Count; j++) // перебираем ингредиенты
                    {
                        str_ingredient += dishs[i].ingredients[j].name; // запоминаем наименование ингредиента
                        if (j != dishs[i].ingredients.Count - 1) // если это не последние ингредиент
                        {
                            str_ingredient += ", "; // ставим запятую
                        }
                    }
                    ingredient.Content = "Состав: " + str_ingredient; // устанавливаем описание ингредиентов
                    ingredient.HorizontalAlignment = System.Windows.HorizontalAlignment.Left; // устанавливаем привязку по горизонтали
                    ingredient.VerticalAlignment = System.Windows.VerticalAlignment.Top; // устанавливаем привязку по вертикали
                    ingredient.Margin = new Thickness(65, 40, 0, 0); // устанавливаем отступы
                    global.Children.Add(ingredient); // добавляем в элемент Grid
                }

                Label price = new Label(); // создаём текст
                price.Content = "Цена: " + dishs[i].sizes[0].price + " р."; // устанавливаем текст
                price.HorizontalAlignment = System.Windows.HorizontalAlignment.Left; // устанавливаем привязку по горизонтали
                price.VerticalAlignment = System.Windows.VerticalAlignment.Bottom; // устанавливаем привязку по вертикали
                price.Margin = new Thickness(65, 0, 0, 10); // устанавливаем отступы
                global.Children.Add(price); // добавляем в элемент Grid

                Label wes = new Label(); // создаём текст
                wes.Content = "Вес: " + dishs[i].sizes[0].wes + " г."; // устанавливаем текст
                wes.HorizontalAlignment = System.Windows.HorizontalAlignment.Left; // устанавливаем привязку по горизонтали
                wes.VerticalAlignment = System.Windows.VerticalAlignment.Bottom; // устанавливаем привязку по вертикали
                wes.Margin = new Thickness(236, 0, 0, 10); // устанавливаем отступы
                global.Children.Add(wes); // добавляем в элемент Grid

                Button button1 = new Button(); // создаём кнопку
                Button button2 = new Button(); // создаём кнопку
                Button button3 = new Button(); // создаём кнопку

                // низ
                Button minus = new Button(); // создаём кнопку
                TextBox count = new TextBox(); // создаём элемент ввода текста
                Button plus = new Button(); // создаём кнопку
                CheckBox order = new CheckBox(); // создаём CheckBox

                button1.Content = dishs[i].sizes[0].size + " см."; // устанавливаем текст
                button1.HorizontalAlignment = System.Windows.HorizontalAlignment.Right; // устанавливаем привязку по горизонтали
                button1.VerticalAlignment = System.Windows.VerticalAlignment.Top; // устанавливаем привязку по вертикали
                button1.Margin = new Thickness(0, 10, 110, 0); // устанавливаем отступы
                button1.Width = 45; // устанавливаем ширину
                button1.Background = Brushes.White; // устанавливаем цвет
                button1.Foreground = (Brush)bc.ConvertFrom("#FFDD3333"); //устанавливаем цвет текста
                button1.Tag = i; // запоминаем id элемента в тег
                button1.Click += delegate // назначаем действие
                {
                    price.Content = "Цена: " + dishs[int.Parse(button1.Tag.ToString())].sizes[0].price + " р."; // обновляем цену
                    wes.Content = "Вес: " + dishs[int.Parse(button1.Tag.ToString())].sizes[0].wes + " г."; // обновляем вес
                    button1.Background = Brushes.White; // изменяем цвет
                    button1.Foreground = (Brush)bc.ConvertFrom("#FFDD3333"); // изменяем цвет текста

                    button2.Background = (Brush)bc.ConvertFrom("#FFDD3333"); // изменяем цвет
                    button2.Foreground = Brushes.White; // изменяем цвет текста
                    button3.Background = (Brush)bc.ConvertFrom("#FFDD3333"); // изменяем цвет
                    button3.Foreground = Brushes.White; // изменяем цвет текста

                    dishs[int.Parse(button1.Tag.ToString())].activeSize = 0; // запоминаем активный размер
                    count.Text = dishs[int.Parse(button1.Tag.ToString())].sizes[0].countOrder.ToString(); // изменяем стоимость блюда
                    order.IsChecked = dishs[int.Parse(button1.Tag.ToString())].sizes[0].orders; // Снимаем галочку выбора блюда
                };
                global.Children.Add(button1); // добавляем в элемент Grid

                button2.Content = dishs[i].sizes[1].size + " см."; // устанавливаем текст
                button2.HorizontalAlignment = System.Windows.HorizontalAlignment.Right; // устанавливаем привязку по горизонтали
                button2.VerticalAlignment = System.Windows.VerticalAlignment.Top; // устанавливаем привязку по вертикали
                button2.Margin = new Thickness(0, 10, 60, 0); // устанавливаем отступы
                button2.Width = 45; // устанавливаем ширину
                button2.Tag = i; // запоминаем id элемента в тег
                button2.Click += delegate // назначаем действие
                {
                    price.Content = "Цена: " + dishs[int.Parse(button2.Tag.ToString())].sizes[1].price + " р."; // обновляем цену
                    wes.Content = "Вес: " + dishs[int.Parse(button2.Tag.ToString())].sizes[1].wes + " г."; // обновляем вес
                    button2.Background = Brushes.White; // изменяем цвет
                    button2.Foreground = (Brush)bc.ConvertFrom("#FFDD3333"); // изменяем цвет текста

                    button1.Background = (Brush)bc.ConvertFrom("#FFDD3333"); // изменяем цвет
                    button1.Foreground = Brushes.White; // изменяем цвет текста
                    button3.Background = (Brush)bc.ConvertFrom("#FFDD3333"); // изменяем цвет
                    button3.Foreground = Brushes.White; // изменяем цвет текста

                    dishs[int.Parse(button1.Tag.ToString())].activeSize = 1; // запоминаем активный размер
                    count.Text = dishs[int.Parse(button1.Tag.ToString())].sizes[1].countOrder.ToString(); // изменяем стоимость блюда
                    order.IsChecked = dishs[int.Parse(button1.Tag.ToString())].sizes[1].orders; // Снимаем галочку выбора блюда
                };
                global.Children.Add(button2); // добавляем в элемент Grid

                button3.Content = dishs[i].sizes[2].size + " см."; // устанавливаем текст
                button3.HorizontalAlignment = System.Windows.HorizontalAlignment.Right; // устанавливаем привязку по горизонтали
                button3.VerticalAlignment = System.Windows.VerticalAlignment.Top; // устанавливаем привязку по вертикали
                button3.Margin = new Thickness(0, 10, 10, 0); // устанавливаем отступы
                button3.Width = 45; // устанавливаем ширину
                button3.Tag = i; // запоминаем id элемента в тег
                button3.Click += delegate // назначаем действие
                {
                    price.Content = "Цена: " + dishs[int.Parse(button2.Tag.ToString())].sizes[2].price + " р."; // обновляем цену
                    wes.Content = "Вес: " + dishs[int.Parse(button2.Tag.ToString())].sizes[2].wes + " г."; // обновляем вес
                    button3.Background = Brushes.White; // изменяем цвет
                    button3.Foreground = (Brush)bc.ConvertFrom("#FFDD3333"); // изменяем цвет текста

                    button1.Background = (Brush)bc.ConvertFrom("#FFDD3333"); // изменяем цвет
                    button1.Foreground = Brushes.White; // изменяем цвет текста
                    button2.Background = (Brush)bc.ConvertFrom("#FFDD3333"); // изменяем цвет
                    button2.Foreground = Brushes.White; // изменяем цвет текста

                    dishs[int.Parse(button1.Tag.ToString())].activeSize = 2; // запоминаем активный размер
                    count.Text = dishs[int.Parse(button1.Tag.ToString())].sizes[2].countOrder.ToString(); // изменяем стоимость блюда
                    order.IsChecked = dishs[int.Parse(button1.Tag.ToString())].sizes[2].orders; // Снимаем галочку выбора блюда
                };
                global.Children.Add(button3); // добавляем в элемент Grid

                minus.Content = "-"; // устанавливаем текст
                minus.HorizontalAlignment = System.Windows.HorizontalAlignment.Right; // устанавливаем привязку по горизонтали
                minus.VerticalAlignment = System.Windows.VerticalAlignment.Bottom; // устанавливаем привязку по вертикали
                minus.Margin = new Thickness(0, 0, 103.6f, 10); // устанавливаем отступы
                minus.Width = 19; // устанавливаем ширину
                minus.Tag = i; // запоминаем id элемента в тег
                minus.Click += delegate // назначаем действие
                {
                    if (count.Text != "") // если текст не равен пустоте
                    {
                        if (int.Parse(count.Text) > 0) // если кол-во заказанных пиц больше 0
                        {
                            count.Text = (int.Parse(count.Text) - 1).ToString(); // вычитаем

                            int id = int.Parse(minus.Tag.ToString()); // Преобразовываем ID
                            dishs[id].sizes[dishs[id].activeSize].countOrder = int.Parse(count.Text); // уменьшаем кол-во заказанных блюд
                        }
                    }
                };
                global.Children.Add(minus); // добавляем в элемент Grid

                count.Text = "0"; // устанавливаем текст
                count.HorizontalAlignment = System.Windows.HorizontalAlignment.Right; // устанавливаем привязку по горизонтали
                count.VerticalAlignment = System.Windows.VerticalAlignment.Bottom; // устанавливаем привязку по вертикали
                count.Margin = new Thickness(0, 0, 33.6f, 10); // устанавливаем отступы
                count.TextWrapping = TextWrapping.Wrap; // выравниваем текст
                count.HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center; 
                count.Width = 65; 
                count.Height = 19; 
                count.Tag = i;
                global.Children.Add(count); 

                plus.Content = "+";
                plus.HorizontalAlignment = System.Windows.HorizontalAlignment.Right; 
                plus.VerticalAlignment = System.Windows.VerticalAlignment.Bottom; 
                plus.Margin = new Thickness(0, 0, 9.6f, 10); 
                plus.Width = 19; 
                plus.Tag = i; 
                plus.Click += delegate 
                {
                    if (count.Text != "") 
                    {
                        if (int.Parse(count.Text) < 15) 
                        {
                            count.Text = (int.Parse(count.Text) + 1).ToString(); 

                            int id = int.Parse(plus.Tag.ToString()); 
                            dishs[id].sizes[dishs[id].activeSize].countOrder = int.Parse(count.Text); 
                        }
                    }
                };
                global.Children.Add(plus); 

                order.Content = "Выбрать"; 
                order.HorizontalAlignment = System.Windows.HorizontalAlignment.Right; 
                order.VerticalAlignment = System.Windows.VerticalAlignment.Bottom; 
                order.Margin = new Thickness(0, 0, 128, 13); 
                order.Tag = i; 
                order.Click += delegate 
                {
                    int id = int.Parse(order.Tag.ToString()); 
                    dishs[id].sizes[dishs[id].activeSize].orders = (bool)order.IsChecked; 
                };
                global.Children.Add(order); 

                parrent.Children.Add(global); 
            }
        }
    }
}
