namespace task5
{
    public partial class Form1 : Form
    {
        // Исходный массив
        private int[] numbers = { 1, 2, 3, 4, 5 };

        public Form1()
        {
            InitializeComponent();
            DisplayOriginalArray();
        }

        // Отображение исходного массива
        private void DisplayOriginalArray()
        {
            orig.Items.Clear();
            foreach (int num in numbers)
            {
                orig.Items.Add(num);
            }
        }

        // Отображение результата
        private void DisplayResultArray(int[] array)
        {
            res.Items.Clear();
            foreach (int num in array)
            {
                res.Items.Add(num);
            }
        }

        // Метод циклического сдвига вправо
        private int[] ShiftRight(int[] array)
        {
            if (array.Length <= 1) return array;

            int[] result = new int[array.Length];
            result[0] = array[array.Length - 1]; // Последний элемент становится первым

            for (int i = 1; i < array.Length; i++)
            {
                result[i] = array[i - 1];
            }

            return result;
        }

        // Обработчик кнопки
        private void button1_Click(object sender, EventArgs e)
        {
            int[] shiftedArray = ShiftRight(numbers);
            DisplayResultArray(shiftedArray);
        }

        // Обработчики можно оставить пустыми
        private void orig_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Можно оставить пустым
        }

        private void res_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Можно оставить пустым
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}