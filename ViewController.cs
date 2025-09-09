namespace Calculator;

public partial class ViewController : NSViewController {
	
        string currentInput = "";
        double firstOperand = 0;
        string currentOperator = "";
        bool isTypingNumber = false;

        public ViewController(IntPtr handle) : base(handle) { }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            OutputLabel.StringValue = "0";
        }

        // 🔢 Number buttons
        partial void ZeroButton(NSObject sender) => AddDigit("0");
        partial void ButtonOne(NSObject sender) => AddDigit("1");
        partial void ButtonTwo(NSObject sender) => AddDigit("2");
        partial void ButtonThree(NSObject sender) => AddDigit("3");
        partial void ButtonFour(NSObject sender) => AddDigit("4");
        partial void ButtonFive(NSObject sender) => AddDigit("5");
        partial void ButtonSix(NSObject sender) => AddDigit("6");
        partial void ButtonSeven(NSObject sender) => AddDigit("7");
        partial void ButtonEight(NSObject sender) => AddDigit("8");
        partial void ButtonNine(NSObject sender) => AddDigit("9");

        // Operator buttons
        partial void AdditionButton(NSObject sender) => SetOperator("+");
        partial void DifferenceButton(NSObject sender) => SetOperator("-");
        partial void ProductButton(NSObject sender) => SetOperator("*");
        partial void QuotientButton(NSObject sender) => SetOperator("/");

        // Equals button
        partial void OutputButton(NSObject sender)
        {
            if (double.TryParse(currentInput, out double secondOperand))
            {
                double result = 0;

                switch (currentOperator)
                {
                    case "+": result = firstOperand + secondOperand; break;
                    case "-": result = firstOperand - secondOperand; break;
                    case "*": result = firstOperand * secondOperand; break;
                    case "/":
                        result = (secondOperand != 0) ? firstOperand / secondOperand : double.NaN;
                        break;
                }

                OutputLabel.StringValue = result.ToString();
                currentInput = result.ToString();
                isTypingNumber = false;
                currentOperator = "";
            }
        }

        partial void CEButton(NSObject sender)
        {
            currentInput = "";
            isTypingNumber = false;
            OutputLabel.StringValue = "0";
        }

        // Clear button
        partial void ClearButton(NSObject sender)
        {
            currentInput = "";
            firstOperand = 0;
            currentOperator = "";
            isTypingNumber = false;
            OutputLabel.StringValue = "0";
        }

        // Undo last digit
        partial void UndoButton(NSObject sender)
        {
            if (currentInput.Length > 0)
            {
                currentInput = currentInput.Substring(0, currentInput.Length - 1);
                OutputLabel.StringValue = currentInput.Length > 0 ? currentInput : "0";
            }
        }

        // Dark Mode Toggle 
        partial void DarkModeSwitchButton(NSObject sender)
        {
            // Toggle between Light and Dark appearance
            if (View.EffectiveAppearance.Name == NSAppearance.NameDarkAqua)
            {
                View.Window.Appearance = NSAppearance.GetAppearance(NSAppearance.NameAqua);
            }
            else
            {
                View.Window.Appearance = NSAppearance.GetAppearance(NSAppearance.NameDarkAqua);
            }
        }

        // Helper functions
        void AddDigit(string digit)
        {
            if (!isTypingNumber)
            {
                currentInput = "";
                isTypingNumber = true;
            }

            currentInput += digit;
            OutputLabel.StringValue = currentInput;
        }

        void SetOperator(string op)
        {
            if (double.TryParse(currentInput, out double value))
            {
                firstOperand = value;
                currentInput = "";
                currentOperator = op;
                isTypingNumber = false;
            }
        }
    
}




