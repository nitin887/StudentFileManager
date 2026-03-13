namespace Students
{
  public  class Student
    {
        public int Id;
        public string Name { get; set; } = string.Empty;
        public int Marks;

        public override string ToString()
        {
            return $"{Id},{Name},{Marks}";
        }
       

        
        
    }
}