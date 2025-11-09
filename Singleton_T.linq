<Query Kind="Program" />

void Main()
{
  var s = Singleton<Foo>.Instance;
  s.Dump();
  
  Thread.Sleep(10000);

  var t = Singleton<Foo>.Instance;
  t.Dump();

}

public class Singleton<T> where T : new()
{
  protected Singleton()
  {
  }

  private static T instance;

  public static T Instance => GetT();

  static T GetT()
  {
    if(instance == null)
      instance = new T();
      
    return instance;
  }
}

public class Foo
{
  public Foo()
  {
    Start = DateTime.Now;
  }
  public DateTime Start{ get; protected set; }
}
