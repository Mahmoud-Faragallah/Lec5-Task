
/*----------- >>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>> Description <<<<<<<<<<<<<<<<<<<<<<< ---------------------------
-- Developer Name  : Mahmoud Faragallah
-- Creation Date   : 15 - 12 - 2025
-- Modify Date     : 15 - 12 - 2025
-- Description     : Lec5 Task1 (List Options)
---------- - >>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>> Core of Procedure <<<<<<<<<<<<<<<<<<<<<---------------------------*/




List<int> ListOfGrades = [];



while (true)

{

    // ------------------------------------------Main Menu ----------------------------------
    Console.WriteLine("Main Menu\n"
                      + "P  -> Print Numbers\n"
                      + "A  -> Add Numbers\n"
                      + "M  -> Display Mean of the Numbers\n"
                      + "S  -> Display the Smallest Number\n"
                      + "L  -> Display the Largest Number\n"
                      + "F  -> Fined Number\n"
                      + "C  -> Clear the Hole List\n"
                      + "R  -> Sort Ascending  << Bonus >>\n"
                      + "D  -> Sort Descending  << Bonus >>\n"
                      + "V  -> Swap Two Values  << Bonus >>\n"
                      + "I  -> Swap Two Indexes  << Bonus >>\n"
                      + "C  -> Clear the Hole List  << Bonus >>\n"
                      + "Q  -> Quit\n");


    Console.WriteLine("Please Enter your Choise");
    string X = Console.ReadLine().ToUpper();
//------------------------------------------------------------------------------------




    switch (X)
    {
        case "P":

            //-------------Print Values --------------------
            if (ListOfGrades.Count == 0)
            {
                Console.WriteLine("List is empty.");
            }
            else
            { 

                for (int i = 0; i < ListOfGrades.Count; i++)

                    Console.WriteLine(ListOfGrades[i]);

            }
            break;
          //----------------------------------------------




        case "A":
       
            //-------------Add Values --------------------

            Console.WriteLine("Please Enter Number");
            int Num = Convert.ToInt32(Console.ReadLine());
            ListOfGrades.Add(Num);
            break;
           //----------------------------------------------


        case  "M":

            //-------------Mean Of Values --------------------

            if (ListOfGrades.Count == 0)
            {
                Console.WriteLine("List is empty.");
            }
            else
            { 
                int Sum = 0;
              for (int i = 0; i < ListOfGrades.Count; i++)
              {
                Sum += ListOfGrades[i];
              }

              
               Console.WriteLine("Mean of Values = " + Sum / ListOfGrades.Count);
            }
            break;
           //----------------------------------------------



        case "S":

            //-------------Smallest Value --------------------
            if (ListOfGrades.Count == 0)
            {
                Console.WriteLine("List is empty.");
                break;
            }

            int smallest = ListOfGrades[0];
            for (int i = 1; i < ListOfGrades.Count; i++)
                if (ListOfGrades[i] < smallest)
                    smallest = ListOfGrades[i];

            Console.WriteLine("Smallest = " + smallest);
            break;
        //----------------------------------------------



        case  "L":
            //-------------largest Value --------------------
            if (ListOfGrades.Count == 0)
            {
                Console.WriteLine("List is empty.");
                break;
            }

            int largest = ListOfGrades[0];
            for (int i = 1; i < ListOfGrades.Count; i++)
                if (ListOfGrades[i] > largest)
                    largest = ListOfGrades[i];

            Console.WriteLine("Largest = " + largest);
            break;
        //----------------------------------------------




        case  "F":

            //-------------Find Value --------------------
            Console.Write("Enter value to find: ");
            int value = Convert.ToInt32(Console.ReadLine());
            bool found = false;

            for (int i = 0; i < ListOfGrades.Count; i++)
            {
                if (ListOfGrades[i] == value)
                {
                    Console.WriteLine($"Found at index {i}");
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("Value not found.");
            break;
        //----------------------------------------------



        case "C":


               //-------------Clear List --------------------
                 ListOfGrades.Clear();

                 Console.WriteLine("List cleared.");
                 break;
           //----------------------------------------------


        case "R":

            // ---------------------Sort Ascending------------------------
            for (int i = 0; i < ListOfGrades.Count - 1; i++)
            {
                for (int j = i + 1; j < ListOfGrades.Count; j++)
                {
                    if (ListOfGrades[i] > ListOfGrades[j])
                    {
                        int temp = ListOfGrades[i];
                        ListOfGrades[i] = ListOfGrades[j];
                        ListOfGrades[j] = temp;
                    }
                }
            }
            Console.WriteLine("Sorted Ascending.");
            break;
            //------------------------------------------------------------------
        
        
        case "D":
            // ---------------------------Sort Descending-----------------------

            for (int i = 0; i < ListOfGrades.Count - 1; i++)
            {
                for (int j = i + 1; j < ListOfGrades.Count; j++)
                {
                    if (ListOfGrades[i] < ListOfGrades[j])
                    {
                        int temp = ListOfGrades[i];
                        ListOfGrades[i] = ListOfGrades[j];
                        ListOfGrades[j] = temp;
                    }
                }
            }
            Console.WriteLine("Sorted Descending.");
           
           break;
           //----------------------------------------------------------
        
        
        case "V":
            // ------------------------Swap Two Values-----------------

            Console.Write("Enter first value: ");
            int v1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second value: ");
            int v2 = Convert.ToInt32(Console.ReadLine());

            int index1 = -1, index2 = -1;

            for (int i = 0; i < ListOfGrades.Count; i++)
            {
                if (ListOfGrades[i] == v1 && index1 == -1)
                    index1 = i;

                if (ListOfGrades[i] == v2 && index2 == -1)
                    index2 = i;
            }

            if (index1 != -1 && index2 != -1)
            {
                int temp = ListOfGrades[index1];
                ListOfGrades[index1] = ListOfGrades[index2];
                ListOfGrades[index2] = temp;
                Console.WriteLine("Values swapped.");
            }
            else
            {
                Console.WriteLine("One or both values not found.");
            }
            break;
            //----------------------------------------------------------------
        
        case "I":
            // ----------------------------Swap Two Indexes----------------------------

            Console.Write("Enter first index: ");
            int i1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second index: ");
            int i2 = Convert.ToInt32(Console.ReadLine());

            if (i1 >= 0 && i1 < ListOfGrades.Count &&
                i2 >= 0 && i2 < ListOfGrades.Count)
            {
                int temp = ListOfGrades[i1];
                ListOfGrades[i1] = ListOfGrades[i2];
                ListOfGrades[i2] = temp;
                Console.WriteLine("Indexes swapped.");
            }
            else
            {
                Console.WriteLine("Invalid index.");
            }
            break;

           //-----------------------------------------------

        case "Q":

            //-------------Quit List --------------------
            Console.WriteLine("Thank You");
            return 0 ;
           //----------------------------------------------



        default:
            Console.WriteLine("Invalid choice.");
            break;


    }




}
