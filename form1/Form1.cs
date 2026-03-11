using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Collections;


namespace form1
{
    public partial class Form1 : Form
    {

        private const string InputFile = "t.txt";
        private const string OutputFile = "t1.txt";
        private string filePathInput;
        private string filePathOutput;
        public Form1()
        {
            InitializeComponent();
            filePathInput = Path.Combine(Application.StartupPath, InputFile);
            filePathOutput = Path.Combine(Application.StartupPath, OutputFile);
            LoadExpressionFromFile();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void LoadExpressionFromFile()
        {
            try
            {
                if (File.Exists(filePathInput))
                {
                    txtExpression.Text = File.ReadAllText(filePathInput, Encoding.UTF8);
                }
                else
                {
                   
                    txtExpression.Text = "(2+3)*5-(4/2)(";
                    File.WriteAllText(filePathInput, txtExpression.Text, Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки файла: {ex.Message}");
            }
        }

        
        private (bool isBalanced, int? errorPosition) CheckBalance(string expression)
        {
            Stack stack = new Stack();

            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];
                if (c == '(')
                {
                    stack.Push(i); 
                }
                else if (c == ')')
                {
                    if (stack.Count == 0)
                    {
                        
                        return (false, i);
                    }
                    stack.Pop(); 
                }
            }

            
            if (stack.Count > 0)
            {
                
                return (false, (int)stack.Pop());
            }

            
            return (true, null);
        }

        

        
        
        private string FixExpression(string expression)
        {
            Stack stack = new Stack();
            Queue toRemove = new Queue(); 
            StringBuilder sb = new StringBuilder(expression);

            
            for (int i = 0; i < sb.Length; i++)
            {
                if (sb[i] == '(')
                {
                    stack.Push(i);
                }
                else if (sb[i] == ')')
                {
                    if (stack.Count == 0)
                    {
                        
                        toRemove.Enqueue(i);
                    }
                    else
                    {
                        stack.Pop();
                    }
                }
            }

            
            int removedCount = 0;
            while (toRemove.Count > 0)
            {
                int index = (int)toRemove.Dequeue() - removedCount;
                sb.Remove(index, 1);
                removedCount++;
            }

            
            while (stack.Count > 0)
            {
                sb.Append(')');
                stack.Pop();
            }

            return sb.ToString();
        }

        private void btnCheckBalance_Click_1(object sender, EventArgs e)
        {
            string expression = txtExpression.Text;
            var result = CheckBalance(expression);

            if (result.isBalanced)
            {
                lblResult.Text = "Скобки сбалансированы.";
                lblResult.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblResult.Text = $"Скобки НЕ сбалансированы. Ошибка в позиции: {result.errorPosition + 1}";
                lblResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void btnfixAndSave_Click(object sender, EventArgs e)
        {
            string expression = txtExpression.Text;
            var result = CheckBalance(expression);


            if (result.isBalanced)
            {
                try
                {
                    File.WriteAllText(filePathOutput, expression, Encoding.UTF8);
                    MessageBox.Show($"Выражение уже сбалансировано. Сохранено в {OutputFile}", "Успех");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                }
                return;
            }


            string fixedExpression = FixExpression(expression);

            try
            {
                File.WriteAllText(filePathOutput, fixedExpression, Encoding.UTF8);
                MessageBox.Show($"Выражение исправлено и сохранено в {OutputFile}", "Успех");


                DialogResult dr = MessageBox.Show("Показать исправленное выражение в поле ввода?", "Вопрос", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    txtExpression.Text = fixedExpression;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }
    }

}

