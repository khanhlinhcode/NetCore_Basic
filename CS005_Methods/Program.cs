/*
tao phuong thuc xinchao in ra dòng chào mừng
- có tên methods -> thi hành xong nó trả về cái gì ?
-> nếu thương thức ấy không trả về kiểu giá trị gì thì ta sử dụng từ khoá void
*/
/*tổng quan về cú pháp phương thức 
- <access modifier> <return type> <method name>(<parameters>)
    + access modifier: public, private, protected, internal
        + public: có thể truy cập từ bất kỳ đâu
        + private: chỉ có thể truy cập trong class
        + protected: chỉ có thể truy cập trong class và các class kế thừa
        + internal: chỉ có thể truy cập trong cùng assembly
    + return type: kiểu dữ liệu trả về của phương thức, nếu không trả về gì thì sử dụng void
        + void: không trả về giá trị gì
        + int: trả về giá trị kiểu số nguyên
        + string: trả về giá trị kiểu chuỗi
        + bool: trả về giá trị kiểu boolean
        + double: trả về giá trị kiểu số thực
        + float: trả về giá trị kiểu số thực
        + char: trả về giá trị kiểu ký tự
        + object: trả về giá trị kiểu đối tượng
    + method name: tên phương thức, đặt theo quy tắc camel  
        + parameters: danh sách các tham số truyền vào phương thức, có thể có hoặc không
        + return statement: câu lệnh trả về giá trị, chỉ có trong phương thức có kiểu trả về khác void
*/
// static là phương thức tĩnh, có thể gọi trực tiếp mà không cần tạo đối tượng


namespace CS005_Methods
{
    class Program
    {
        public void Main(string[] args)
        {
            xinchao();
            Console.WriteLine("Hello, Methods!");
        }
        static void xinchao()
        {
            Console.WriteLine("Methods Xin chào!");
        }
    }


}
