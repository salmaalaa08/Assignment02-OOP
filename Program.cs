using System.Security.Cryptography.X509Certificates;

namespace Assignment02oop
{
    class Program
    {
        static void Main(){
            #region Part 01: Therotical Questions
                #region Q1
                    #region a)
                    // 1- Firlds are public and any value can be assign to it.
                    // 2- No validation of the process of adding the amount to the balance.
                    #endregion
                    #region b)
                    // Make the fields public
                    // Create property for each one of them
                    // Add validation in the setter of property 
                    // Expose behavior using methods instead of direct field access.
                    #endregion
                    #region c)
                    // Anyone can change data, no validation, and break encapsulation priciple of hiding data.
                    #endregion
                #endregion
                #region Q2
                    #region Field
                    // Direct data change
                    // No validation
                    // Breaks encapsulation
                    #endregion
                    #region Property
                    // Controlled access
                    // Can validate
                    // Enforces encapsulation
                    // // Can contain logic
                    #endregion
                    #region Example of Read-Only property
                    // class Addition
                    // {
                    //     public int a {get; set;}
                    //     public int b {get; set;}
                    //     public int Sum{
                    //         get{return a + b;}
                    //     }
                    // }
                    #endregion
                #endregion
                #region Q3
                    #region a)
                    // this[int index] called Indexer
                    // Validate keys and handle missing data. Collections, caches, dictionaries
                    #endregion
                    #region b)
                    // set
                    // {
                    //     if(Index >= 0 && Index < names.Length)
                    //         names[index] = value;
                    // }
                    #endregion
                    #region c)
                    // Yes, but must be of different datatypes or multiple
                    // public string this[int index]{get; set;}
                    // public string this[string name]{get; set;}
                    #endregion
                #endregion
                #region Q4
                    #region a)
                    // It means that TotalOrders belong to the Order class, not to the objects of the class
                    // The Item field belongs to an object and need an initialized object to be used.
                    #endregion
                    #region b)
                    // No, because static method needs an object of the item field to access it.
                    #endregion
                #endregion
            #endregion
        }
    }
}