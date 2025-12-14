using AWE.DAL; // Cần reference đến DAL

namespace AWE.BLL
{
    public class UserBLL
    {
        private UserDAL userDAL = new UserDAL();

        // Hàm này được Presentation Layer (Desktop/Web) gọi
        public bool ValidateLogin(string username, string password)
        {
            // Logic kiểm tra nghiệp vụ bổ sung (nếu cần):
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            // Gọi hàm từ DAL để xác thực với Database
            return userDAL.AuthenticateUser(username, password);
        }

        // Wrapper to create a new user through BLL
        public bool CreateUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)) return false;
            return userDAL.CreateUser(username, password);
        }

        // Wrapper to update a user's password through BLL
        public bool UpdateUserPassword(string username, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(newPassword)) return false;
            return userDAL.UpdatePassword(username, newPassword);
        }
    }
}