namespace cruduserexe.ViewModel;
using cruduserexe.Models;

    public class UserIndexViewModel
    {
        public List<User>Users { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

    public UserIndexViewModel(List<User> users, int currentPage, int totalPages)
    {   
        Users = users; 
        CurrentPage = currentPage; 
        TotalPages = totalPages;
    }

    

    }

