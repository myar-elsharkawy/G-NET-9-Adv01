namespace Assigment1_Advanced
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            // Generic Class is type parameter that replace the actual type when creating an object
            // We use Generics when:
            // 1. We need type safety
            // 2. We want to avoid Boxing and Unboxing which lowers the performance
            // 3. We want to write the implementation once

            #endregion

            #region Q2

            /*
             class Container<T>{
                public T X {get; set;}

            public void Add(T x){
                    X=x;          
            }

            public T Get();
                return X;      
            }
             */

            #endregion

            #region Q3
            // Multiple Type Paramaters in generic is when a class have more than one parameter

            /*
             class Pair<Tkey , Tvalue> {
                public Tkey Key {get; set;}
                public Tvalue Value {get; set;}
                
                public Pair(Tkey key , Tvalue value){
                    Key = key;
                    Value = value;      
                }
            }
            */

            #endregion

            #region Q4
            // Generic Methods is declare its type parameter and can exist in generic or non generic class
            /*
                 public void Swap<T>(ref T a, ref T b)
                 {
                     T temp = a;
                     a = b;
                     b = temp;
                 }    
             */

            #endregion

            #region Q5
            /*
                 public T Max<T>(T a, T b) where T : IComparable<T>
                 {
                    return a.CompareTo(b) > 0 ? a : b;
                 }          
             */
            #endregion

            #region Q6
            // Generic Interface define contracts with type parameters and classes implementing them specify the actual types

            /*public interface IRepository<T>
                {
                    T? GetById(int id);
                    IEnumerable<T> GetAll();
                    void Add(T entity);
                    void Update(T entity);
                    void Delete(int id);
                }
            */

            #endregion

            #region Q7
            // Struct constraint restricts T to value types only  (where T : struct)

            /*
            class Container<T> where T : struct {
                public T X {get; set;}

                public void Add(T x){
                        X=x;          
                }
               
                public T Get();
                    return X;      
                }
            */
            #endregion

            #region Q8
            // Class constraint restricts T to ref types only (where T : class)

            /*
            class Container<T> where T : class {
                public T X {get; set;}
            
                public void Add(T x){
                        X=x;          
                }
            
                public T Get();
                    return X;      
                }
            */
            #endregion

            #region Q9
            // new() constraint requires T to have public parameterless constructor (where T : new())

            /*
             class Container<T> where T : new() {
  
                public T Get();
                    return new T();      
                }
            */

            #endregion

            #region Q10
            // Interface constraint requires T to implement a specific interface (where T : IInterface)

            /*
            public interface IDisplay
            {
                void Display();
            }
            
            public class Printer<T> where T : IDisplay
            {
                public void DisplayItem(T item)
                {
                    item.Display(); 
                }
            }
             
             */
            #endregion

            #region Q11 
            // base class constraint restrict that T must inherit from the base class (where T : BaseClass)
            /*
            public class Animal
            {
                public void Speak()
                {
                    Console.WriteLine("Sound");
                }
            }
          
            public class Dog<T> where T : Animal
            {
                private T _animal;
          
                public void Dog(T animal)
                {
                    _animal = animal;
                }
            }
            */
            #endregion

            #region Q12
            // we apply multiple constraints by combining many constraints for single type parameter 
            /*
            public class Dog<T> where T : Animal , class , IDisplay
            {
                private T _animal;
          
                public void Dog(T animal)
                {
                    _animal = animal;
                }
            }
                 
             */
            #endregion

            #region Q13
            // Default in Generics returns the default value for type T (null for reference type and 0 for value types)
            #endregion

            #region Q14
            /*
            public class SafeList<T>{

                 private T index;
                 private bool _hasIndex;

                 public T GetindexOrDefault()
                 {
                     return _hasIndex? index : default;
                 }                        
            }         
            */

            #endregion

            #region Q15
            // Covariance allow us to use more derived type than originally specified and we use OUT keyword which indicate to us covariance in generic type parameter
            #endregion

            #region Q16
            // Contravariance allow us to use less derived type than originally specified and we use IN keyword to indicate contravariance in generic type parameter
            #endregion

            #region Q17
            // Covariance use more derived type where base is expected and use keyword OUT and used as output only and can't pass T as method parameter
            // Contravariance use more general type where a specific is expected and use keyword IN and T used as Input only and can't return T from method
            #endregion

            #region Q18
            // Static members in generics : each generic type has its copy of static fields seprate from other copies
            #endregion

            #region Q19
            // A class can inherit from a generic class by specifying the generic type parameters in its declaration
            #endregion

            #region Q20
            /*
            public class Cache<TKey, TValue>
            {
            
                public void Add(TKey key, TValue value, int expirationSeconds = 0)
                {
                    DateTime expireAt = expirationSeconds > 0 
                        ? DateTime.Now.AddSeconds(expirationSeconds) 
                        : DateTime.MaxValue;
            
                    _items[key] = new CacheItem { Value = value, Expiration = expireAt };
                }
            
                public TValue Get(TKey key)
                {
                    if (_items.ContainsKey(key))
                    {
                        var item = _items[key];
                        if (DateTime.Now <= item.Expiration)
                            return item.Value;
            
                        _items.Remove(key);
                    }
                    return default(TValue);
                }
            
            
                public bool Remove(TKey key)
                {
                    return _items.Remove(key);
                }
            
                
                public bool Contains(TKey key)
                {
                    if (_items.ContainsKey(key))
                    {
                        if (DateTime.Now <= _items[key].Expiration)
                            return true;    
                        _items.Remove(key);
                    }
                    return false;
                }
                      
                         
           */
            #endregion





        }
    }
}