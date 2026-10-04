using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Schedule_Management.Filters;
using Schedule_Management.Models;
using Schedule_Management.ViewModels;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Schedule_Management.ViewModels.AdminDashboardViewModel;

namespace Schedule_Management.Controllers
{
    [RoleAuthorize("Admin")]
    public class AdminController : Controller
    {

        private readonly ScheduleManagementDbContext _context;
        public AdminController(ScheduleManagementDbContext context)
        {
            _context = context;
        }

        //Once the user is logged in if by mistakely the user hits the back button the browser will take the user to the previous page which is the login page.
        //To avoid this we will use the ResponseCache attribute to prevent caching of the login page. This will ensure that when the user hits the back button, they will be redirected to the dashboard page instead of the login page.
        #region Admin Dashboard 
        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Dashboard()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var startDate = DateTime.Today.AddDays(-6);
            var endDate = DateTime.Today.AddDays(1);

            var last7DaysBookings = await _context.Bookings
            .AsNoTracking()
            .Where(x =>
                x.BookedOn >= startDate &&
                x.BookedOn < endDate)
            .GroupBy(x => x.BookedOn.Date)
            .Select(g => new
            {
                Date = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

            var model = new AdminDashboardViewModel
            {
                // =========================
                // USERS
                // =========================

                TotalUsers = await _context.Users.AsNoTracking().CountAsync(x => x.Role.RoleName == "User"),

                TotalCoaches = await _context.Users.AsNoTracking().CountAsync(x => x.Role.RoleName == "Coach"),


                // =========================
                // ACTIVITY TYPES
                // =========================

                TotalActivityTypes = await _context.ActivityTypes.AsNoTracking().CountAsync(),


                // =========================
                // BOOKINGS
                // =========================

                TotalBookings = await _context.Bookings
                    .AsNoTracking()
                    .CountAsync(),

                TodayBookings = await _context.Bookings
                    .AsNoTracking()
                    .CountAsync(x =>
                        x.Availability.AvailableDate == today),

                UpcomingBookings = await _context.Bookings
                    .AsNoTracking()
                    .CountAsync(x =>
                        x.Availability.AvailableDate >= today &&
                        x.BookingStatus != "Cancelled" &&
                        x.BookingStatus != "Completed"),

                CompletedBookings = await _context.Bookings
                    .AsNoTracking()
                    .CountAsync(x =>
                        x.BookingStatus == "Completed"),

                CancelledBookings = await _context.Bookings
                    .AsNoTracking()
                    .CountAsync(x =>
                        x.BookingStatus == "Cancelled"),


                // =========================
                // RECENT BOOKINGS
                // =========================

                RecentBookings = await _context.Bookings
                    .AsNoTracking()
                    .OrderByDescending(x => x.BookedOn)
                    .Take(5)
                    .Select(x => new AdminDashboardViewModel.RecentBookingViewModel
                    {
                        BookingId = x.BookingId,

                        UserName = x.User.FullName,

                        CoachName = x.Availability.Coach.FullName,

                        ActivityName = x.Availability.ActivityType.ActivityName,

                        BookingDate = x.Availability.AvailableDate,

                        StartTime = x.Availability.StartTime,

                        EndTime = x.Availability.EndTime,

                        Status = x.BookingStatus
                    })
                    .ToListAsync()
            };

            for (int i = 0; i < 7; i++)
            {
                var date = startDate.AddDays(i);
                model.BookingChartLabels.Add(date.ToString("dd MMM"));
                var bookingCount = last7DaysBookings.FirstOrDefault(x => x.Date == date.Date);
                model.BookingChartData.Add(bookingCount?.Count ?? 0
                );
            }

            return View(model);
        }

        #endregion

        //Users List
        //[HttpGet]
        //public async Task<IActionResult> Users(string? search, string? role, string? status, string? sortOrder, int page = 1)
        //{
        //    string? roleName =
        //        HttpContext.Session.GetString("RoleName");

        //    if (roleName != "Admin")
        //    {
        //        return RedirectToAction(
        //            "Login",
        //            "Account"
        //        );
        //    }
        //    // STEP 1: Query start
        //    var query = _context.Users
        //     .Include(x => x.Role)
        //     .AsNoTracking()
        //     .AsQueryable();

        //    // STEP 2: Search filter    
        //    if (!string.IsNullOrWhiteSpace(search))
        //    {
        //        search = search.Trim();

        //        query = query.Where(x =>
        //            x.FullName.Contains(search) ||
        //            x.Email.Contains(search) ||
        //              (x.PhoneNumber != null &&
        //                 x.PhoneNumber.Contains(search)));
        //    }

        //    // STEP 3: Role filter
        //    if (!string.IsNullOrWhiteSpace(role))
        //    {
        //        query = query.Where(x =>
        //            x.Role.RoleName == role);
        //    }

        //    if (!string.IsNullOrWhiteSpace(status))
        //    {
        //        if (status == "Active")
        //        {
        //            query = query.Where(x => x.IsActive == true);
        //        }
        //        else if (status == "Inactive")
        //        {
        //            query = query.Where(x => x.IsActive == false);
        //        }
        //    }

        //    query = sortOrder switch
        //    {
        //        "name_desc" => query.OrderByDescending(x => x.FullName),

        //        "oldest" => query.OrderBy(x => x.CreatedOn),

        //        "newest" => query.OrderByDescending(x => x.CreatedOn),

        //        _ => query.OrderBy(x => x.FullName)
        //    };


        //    // STEP 6: Pagination information
        //    int pageSize = 5;

        //    int totalRecords = await query.CountAsync();

        //    int totalPages = (int)Math.Ceiling(
        //        totalRecords / (double)pageSize
        //    );

        //    if (page < 1)
        //    {
        //        page = 1;
        //    }

        //    if (page > totalPages && totalPages > 0)
        //    {
        //        page = totalPages;
        //    }


        //    // STEP 4: Final query
        //    var users = await query
        //        .AsNoTracking()
        //        .Where(u =>
        //            u.Role.RoleName == "User" ||
        //            u.Role.RoleName == "Coach")
        //        .OrderByDescending(u => u.CreatedOn)
        //        .Select(u => new UserListViewModel
        //        {
        //            UserId = u.UserId,
        //            FullName = u.FullName,
        //            Email = u.Email,
        //            PhoneNumber = u.PhoneNumber,
        //            RoleName = u.Role.RoleName,

        //            DistrictName = u.District != null
        //                ? u.District.DistrictName
        //                : "Not Available",

        //            IsActive = u.IsActive,
        //            CreatedOn = u.CreatedOn
        //        })
        //        .ToListAsync();

        //    ViewBag.Search = search;
        //    ViewBag.Role = role;
        //    ViewBag.Status = status;
        //    ViewBag.SortOrder = sortOrder;
        //    return View(users);
        //}

        [HttpGet]
        public async Task<IActionResult> Users(string? search,string? role,string? status,string? sortOrder,int page = 1)
        {
            // STEP 1: Query start
            var query = _context.Users
                .Include(x => x.Role)
                .AsNoTracking()
                .AsQueryable();


            // Only User and Coach
            query = query.Where(x =>
                x.Role.RoleName == "User" ||
                x.Role.RoleName == "Coach");


            // STEP 2: Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.FullName.Contains(search) ||
                    x.Email.Contains(search) ||
                    (x.PhoneNumber != null &&
                     x.PhoneNumber.Contains(search)));
            }


            // STEP 3: Role Filter
            if (!string.IsNullOrWhiteSpace(role))
            {
                query = query.Where(x =>
                    x.Role.RoleName == role);
            }


            // STEP 4: Status Filter
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status == "Active")
                {
                    query = query.Where(x => x.IsActive);
                }
                else if (status == "Inactive")
                {
                    query = query.Where(x => !x.IsActive);
                }
            }


            // STEP 5: Sorting
            query = sortOrder switch
            {
                "name_desc" =>
                    query.OrderByDescending(x => x.FullName),

                "oldest" =>
                    query.OrderBy(x => x.CreatedOn),

                "newest" =>
                    query.OrderByDescending(x => x.CreatedOn),

                _ =>
                    query.OrderBy(x => x.FullName)
            };


            // STEP 6: Pagination information
            int pageSize = 5;

            int totalRecords = await query.CountAsync();

            int totalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize
            );

            if (page < 1)
            {
                page = 1;
            }

            if (page > totalPages && totalPages > 0)
            {
                page = totalPages;
            }


            // STEP 7: Current page ka data
            var users = await query

                .Skip((page - 1) * pageSize)

                .Take(pageSize)

                .Select(x => new UserListViewModel
                {
                    UserId = x.UserId,
                    FullName = x.FullName,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    RoleName = x.Role.RoleName,

                    DistrictName = x.District != null
                        ? x.District.DistrictName
                        : "Not Available",

                    IsActive = x.IsActive,
                    CreatedOn = x.CreatedOn
                })

                .ToListAsync();


            // STEP 8: ViewBag
            ViewBag.Search = search;
            ViewBag.Role = role;
            ViewBag.Status = status;
            ViewBag.SortOrder = sortOrder;

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;


            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> GetUserById(int id)
        {
          
            var user = await _context.Users
                .Where(x => x.UserId == id)
                .Select(x => new
                {
                    x.UserId,
                    x.FullName,
                    x.Email,
                    x.PhoneNumber,
                    x.FullAddress,
                    x.RoleId
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return Json(new
                {
                    success = false,
                    message = "User not found"
                });
            }

            return Json(new
            {
                success = true,
                data = user
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUser(EditUserViewModel model)
        {    
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter valid details."
                });
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.UserId == model.UserId);

            if (user == null)
            {
                return Json(new
                {
                    success = false,
                    message = "User not found."
                });
            }

            bool emailExists = await _context.Users
                .AnyAsync(x =>
                    x.Email == model.Email &&
                    x.UserId != model.UserId);

            if (emailExists)
            {
                return Json(new
                {
                    success = false,
                    message = "Email already exists."
                });
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.FullAddress = model.FullAddress;
            user.ModifiedOn = DateTime.Now;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "User updated successfully."
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeUserStatus(int id)
        {
            int adminId =
            HttpContext.Session.GetInt32("UserId")!.Value;

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.UserId == id);

            if (user == null)
            {
                return Json(new
                {
                    success = false,
                    message = "User not found."
                });
            }

            user.IsActive = !user.IsActive;
            user.ModifiedOn = DateTime.Now;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = user.IsActive
                    ? "User activated successfully."
                    : "User deactivated successfully.",
                isActive = user.IsActive
            });
        }

        //private bool IsAdminLoggedIn(out int adminId)
        //{
        //    adminId = 0;

        //    string? roleName =
        //        HttpContext.Session.GetString("RoleName");

        //    int? userId =
        //        HttpContext.Session.GetInt32("UserId");

        //    if (roleName != "Admin" || !userId.HasValue)
        //    {
        //        return false;
        //    }

        //    adminId = userId.Value;
        //    return true;
        //}

        [HttpGet]
        public async Task<IActionResult> Bookings(string? search,string? status, DateOnly? date, string? sortOrder, int page = 1)
        {
            var query = _context.Bookings
            .Include(x => x.User)
            .Include(x => x.Availability)
                .ThenInclude(x => x.Coach)
            .Include(x => x.Availability)
                .ThenInclude(x => x.ActivityType)
            .AsQueryable();


            // SEARCH
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.User.FullName.Contains(search) ||
                    x.Availability.Coach.FullName.Contains(search) ||
                    x.Availability.ActivityType.ActivityName.Contains(search));
            }


            // STATUS FILTER
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(x =>
                    x.BookingStatus == status);
            }

            // DATE FILTER
            if (date.HasValue)
            {
                query = query.Where(x =>
                    x.Availability.AvailableDate == date.Value);
            }

            // SORTING
            query = sortOrder switch
            {
                "date_asc" => query
                    .OrderBy(x => x.Availability.AvailableDate)
                    .ThenBy(x => x.Availability.StartTime),

                "user_asc" => query
                    .OrderBy(x => x.User.FullName)
                    .ThenBy(x => x.Availability.AvailableDate),

                "coach_asc" => query
                    .OrderBy(x => x.Availability.Coach.FullName)
                    .ThenBy(x => x.Availability.AvailableDate),

                "activity_asc" => query
                    .OrderBy(x => x.Availability.ActivityType.ActivityName)
                    .ThenBy(x => x.Availability.AvailableDate),

                _ => query
                    .OrderByDescending(x => x.Availability.AvailableDate)
                    .ThenByDescending(x => x.Availability.StartTime)
            };

            //pagination
            // PAGINATION
            int pageSize = 5;

            int totalRecords = await query.CountAsync();

            int totalPages =
                (int)Math.Ceiling(totalRecords / (double)pageSize);

            if (page < 1)
            {
                page = 1;
            }

            if (page > totalPages && totalPages > 0)
            {
                page = totalPages;
            }

            var bookings = await _context.Bookings
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new AdminBookingViewModel
                {
                    BookingId = x.BookingId,

                    UserName = x.User.FullName,

                    CoachName = x.Availability.Coach.FullName,

                    ActivityName = x.Availability.ActivityType.ActivityName,

                    BookingDate = x.Availability.AvailableDate,

                    StartTime = x.Availability.StartTime,

                    EndTime = x.Availability.EndTime,

                    BookingStatus = x.BookingStatus,

                    BookedOn = x.BookedOn,

                    IsActive = x.IsActive
                })
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.Status = status;
            ViewBag.SelectedDate = date;
            ViewBag.SortOrder = sortOrder;

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;

            return View(bookings);
        }

        #region Countries all Functionalities
        [HttpGet]
        public async Task<IActionResult> Countries(string? search,string? status,int page = 1)
        {
            var query = _context.Countries.AsQueryable();

            // SEARCH
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.CountryName.Contains(search) ||
                    x.Iso2.Contains(search) ||
                    (x.Iso3 != null && x.Iso3.Contains(search)) ||
                    (x.PhoneCode != null && x.PhoneCode.Contains(search)));
            }

            // STATUS FILTER
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status == "Active")
                {
                    query = query.Where(x => x.IsActive);
                }
                else if (status == "Inactive")
                {
                    query = query.Where(x => !x.IsActive);
                }
            }

            // SORT
            query = query.OrderBy(x => x.CountryName);

            // PAGINATION
            int pageSize = 5;

            int totalRecords = await query.CountAsync();

            int totalPages =
                (int)Math.Ceiling(totalRecords / (double)pageSize);

            if (page < 1)
                page = 1;

            if (page > totalPages && totalPages > 0)
                page = totalPages;

            var countries = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new CountryViewModel
                {
                    CountryId = x.CountryId,
                    CountryName = x.CountryName,
                    Iso2 = x.Iso2,
                    Iso3 = x.Iso3,
                    PhoneCode = x.PhoneCode,
                    IsActive = x.IsActive
                })
                .ToListAsync();

            // PRESERVE FILTER VALUES
            ViewBag.Search = search;
            ViewBag.Status = status;

            // PAGINATION VALUES
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;

            return View(countries);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCountry(CountryCreateViewModel model)
        {
            int? adminId = HttpContext.Session.GetInt32("UserId");

            if (!adminId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter valid country details."
                });
            }

            model.CountryName = model.CountryName.Trim();
            model.Iso2 = model.Iso2.Trim().ToUpper();

            if (!string.IsNullOrWhiteSpace(model.Iso3))
            {
                model.Iso3 = model.Iso3.Trim().ToUpper();
            }

            if (!string.IsNullOrWhiteSpace(model.PhoneCode))
            {
                model.PhoneCode = model.PhoneCode.Trim();
            }

            bool countryExists = await _context.Countries
                .AnyAsync(x =>
                    x.CountryName == model.CountryName ||
                    x.Iso2 == model.Iso2);

            if (countryExists)
            {
                return Json(new
                {
                    success = false,
                    message = "Country name or ISO2 code already exists."
                });
            }

            var country = new Country
            {
                CountryName = model.CountryName,
                Iso2 = model.Iso2,
                Iso3 = model.Iso3,
                PhoneCode = model.PhoneCode,

                IsActive = true,

                CreatedOn = DateTime.UtcNow,
                CreatedBy = adminId.Value
            };

            _context.Countries.Add(country);

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Country added successfully."
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCountry(CountryEditViewModel model)
        {
            int? adminId = HttpContext.Session.GetInt32("UserId");

            if (!adminId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter valid country details."
                });
            }

            var country = await _context.Countries
                .FirstOrDefaultAsync(x =>
                    x.CountryId == model.CountryId);

            if (country == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Country not found."
                });
            }

            model.CountryName = model.CountryName.Trim();
            model.Iso2 = model.Iso2.Trim().ToUpper();

            if (!string.IsNullOrWhiteSpace(model.Iso3))
            {
                model.Iso3 = model.Iso3.Trim().ToUpper();
            }

            if (!string.IsNullOrWhiteSpace(model.PhoneCode))
            {
                model.PhoneCode = model.PhoneCode.Trim();
            }

            // Check duplicate except current country
            bool duplicateExists = await _context.Countries
                .AnyAsync(x =>
                    x.CountryId != model.CountryId &&
                    (x.CountryName == model.CountryName ||
                     x.Iso2 == model.Iso2));

            if (duplicateExists)
            {
                return Json(new
                {
                    success = false,
                    message = "Country name or ISO2 code already exists."
                });
            }

            country.CountryName = model.CountryName;
            country.Iso2 = model.Iso2;
            country.Iso3 = model.Iso3;
            country.PhoneCode = model.PhoneCode;

            country.ModifiedOn = DateTime.UtcNow;
            country.ModifiedBy = adminId.Value;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Country updated successfully."
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]  
        public async Task<IActionResult> ToggleCountryStatus(int id)
        {
            int? adminId = HttpContext.Session.GetInt32("UserId");

            if (!adminId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var country = await _context.Countries
                .FirstOrDefaultAsync(x => x.CountryId == id);

            if (country == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Country not found."
                });
            }

            country.IsActive = !country.IsActive;
            country.ModifiedOn = DateTime.UtcNow;
            country.ModifiedBy = adminId.Value;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                isActive = country.IsActive,
                message = country.IsActive
                    ? "Country activated successfully."
                    : "Country deactivated successfully."
            });
        }

        #endregion

        #region States all functionalities

        [HttpGet]
        public async Task<IActionResult> States(string? search,int? countryId,string? status,int page = 1)
        {
            var query = _context.States
                .Include(x => x.Country)
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.StateName.Contains(search) ||
                    x.StateCode.Contains(search) ||
                    x.Country.CountryName.Contains(search));
            }

            // Country Filter
            if (countryId.HasValue)
            {
                query = query.Where(x => x.CountryId == countryId.Value);
            }

            // Status Filter
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status == "Active")
                {
                    query = query.Where(x => x.IsActive);
                }
                else if (status == "Inactive")
                {
                    query = query.Where(x => !x.IsActive);
                }
            }

            // Sorting
            query = query
                .OrderBy(x => x.Country.CountryName)
                .ThenBy(x => x.StateName);

            // Pagination
            int pageSize = 10;

            int totalRecords = await query.CountAsync();

            int totalPages =
                (int)Math.Ceiling(totalRecords / (double)pageSize);

            if (page < 1)
                page = 1;

            if (page > totalPages && totalPages > 0)
                page = totalPages;

            var states = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new StateViewModel
                {
                    StateId = x.StateId,
                    CountryId = x.CountryId,
                    CountryName = x.Country.CountryName,
                    StateName = x.StateName,
                    StateCode = x.StateCode,
                    IsActive = x.IsActive
                })
                .ToListAsync();

            // Country dropdown
            ViewBag.Countries = await _context.Countries
                .Where(x => x.IsActive)
                .OrderBy(x => x.CountryName)
                .Select(x => new
                {
                    x.CountryId,
                    x.CountryName
                })
                .ToListAsync();

            // Preserve filters
            ViewBag.Search = search;
            ViewBag.CountryId = countryId;
            ViewBag.Status = status;

            // Pagination
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;

            return View(states);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateState(StateCreateViewModel model)
        {
            int? adminId = HttpContext.Session.GetInt32("UserId");

            if (!adminId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter valid state details."
                });
            }

            model.StateName = model.StateName.Trim();
            model.StateCode = model.StateCode.Trim().ToUpper();

            bool countryExists = await _context.Countries.AnyAsync(x =>x.CountryId == model.CountryId &&x.IsActive);

            if (!countryExists)
            {
                return Json(new
                {
                    success = false,
                    message = "Selected country is invalid or inactive."
                });
            }

            bool duplicateExists = await _context.States.AnyAsync(x =>x.CountryId == model.CountryId &&x.StateCode == model.StateCode);

            if (duplicateExists)
            {
                return Json(new
                {
                    success = false,
                    message = "This state code already exists for the selected country."
                });
            }

            var state = new State
            {
                CountryId = model.CountryId,
                StateName = model.StateName,
                StateCode = model.StateCode,

                IsActive = true,

                CreatedOn = DateTime.UtcNow,
                CreatedBy = adminId.Value
            };

            _context.States.Add(state);

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "State added successfully."
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditState(StateEditViewModel model)
        {
            int? adminId = HttpContext.Session.GetInt32("UserId");

            if (!adminId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter valid state details."
                });
            }

            var state = await _context.States
                .FirstOrDefaultAsync(x => x.StateId == model.StateId);

            if (state == null)
            {
                return Json(new
                {
                    success = false,
                    message = "State not found."
                });
            }

            model.StateName = model.StateName.Trim();
            model.StateCode = model.StateCode.Trim().ToUpperInvariant();

            // Selected country must exist and be active
            bool countryExists = await _context.Countries
                .AnyAsync(x =>
                    x.CountryId == model.CountryId &&
                    x.IsActive);

            if (!countryExists)
            {
                return Json(new
                {
                    success = false,
                    message = "Selected country is invalid or inactive."
                });
            }

            // Duplicate StateCode check, excluding current State
            bool duplicateExists = await _context.States
                .AnyAsync(x =>
                    x.StateId != model.StateId &&
                    x.CountryId == model.CountryId &&
                    x.StateCode == model.StateCode);

            if (duplicateExists)
            {
                return Json(new
                {
                    success = false,
                    message = "This state code already exists for the selected country."
                });
            }

            state.CountryId = model.CountryId;
            state.StateName = model.StateName;
            state.StateCode = model.StateCode;

            state.ModifiedOn = DateTime.UtcNow;
            state.ModifiedBy = adminId.Value;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "State updated successfully."
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStateStatus(int id)
        {
            int? adminId = HttpContext.Session.GetInt32("UserId");

            if (!adminId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var state = await _context.States
                .FirstOrDefaultAsync(x => x.StateId == id);

            if (state == null)
            {
                return Json(new
                {
                    success = false,
                    message = "State not found."
                });
            }

            state.IsActive = !state.IsActive;

            state.ModifiedOn = DateTime.UtcNow;
            state.ModifiedBy = adminId.Value;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                isActive = state.IsActive,
                message = state.IsActive
                    ? "State activated successfully."
                    : "State deactivated successfully."
            });
        }

        #endregion

        #region Districts all functionalities
        [HttpGet]
        public async Task<IActionResult> Districts(string? search,int? countryId,int? stateId,string? status,int page = 1)
        {
            var query = _context.Districts
                .AsNoTracking()
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.DistrictName.Contains(search) ||
                    x.DistrictCode.Contains(search) ||
                    x.State.StateName.Contains(search) ||
                    x.State.Country.CountryName.Contains(search));
            }

            // Country Filter
            if (countryId.HasValue)
            {
                query = query.Where(x =>
                    x.State.CountryId == countryId.Value);
            }

            // State Filter
            if (stateId.HasValue)
            {
                query = query.Where(x =>
                    x.StateId == stateId.Value);
            }

            // Status Filter
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status == "Active")
                {
                    query = query.Where(x => x.IsActive);
                }
                else if (status == "Inactive")
                {
                    query = query.Where(x => !x.IsActive);
                }
            }

            // Sorting
            query = query
                .OrderBy(x => x.DistrictId);

            // Pagination
            int pageSize = 10;

            int totalRecords = await query.CountAsync();

            int totalPages =
                (int)Math.Ceiling(totalRecords / (double)pageSize);

            if (page < 1)
                page = 1;

            if (page > totalPages && totalPages > 0)
                page = totalPages;

            var districts = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new DistrictViewModel
                {
                    DistrictId = x.DistrictId,

                    StateId = x.StateId,

                    CountryId = x.State.CountryId,

                    CountryName = x.State.Country.CountryName,

                    StateName = x.State.StateName,

                    DistrictName = x.DistrictName,

                    DistrictCode = x.DistrictCode,

                    IsActive = x.IsActive
                })
                .ToListAsync();

            // Countries for filter / Add modal
            ViewBag.Countries = await _context.Countries
                .Where(x => x.IsActive)
                .OrderBy(x => x.CountryName)
                .Select(x => new
                {
                    x.CountryId,
                    x.CountryName
                })
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.CountryId = countryId;
            ViewBag.StateId = stateId;
            ViewBag.Status = status;

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;

            return View(districts);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDistrict(DistrictCreateViewModel model)
        {
            int? adminId = HttpContext.Session.GetInt32("UserId");

            if (!adminId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter valid district details."
                });
            }

            model.DistrictName = model.DistrictName.Trim();
            model.DistrictCode = model.DistrictCode.Trim().ToUpperInvariant();

            // Check selected State
            bool stateExists = await _context.States
                .AnyAsync(x =>
                    x.StateId == model.StateId &&
                    x.IsActive);

            if (!stateExists)
            {
                return Json(new
                {
                    success = false,
                    message = "Selected state is invalid or inactive."
                });
            }

            // DistrictCode must be unique inside that State
            bool duplicateExists = await _context.Districts
                .AnyAsync(x =>
                    x.StateId == model.StateId &&
                    x.DistrictCode == model.DistrictCode);

            if (duplicateExists)
            {
                return Json(new
                {
                    success = false,
                    message = "This district code already exists for the selected state."
                });
            }

            var district = new District
            {
                StateId = model.StateId,
                DistrictName = model.DistrictName,
                DistrictCode = model.DistrictCode,

                IsActive = true,

                CreatedOn = DateTime.UtcNow,
                CreatedBy = adminId.Value
            };

            _context.Districts.Add(district);

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "District added successfully."
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetStatesByCountry(int countryId)
        {
            var states = await _context.States
                .AsNoTracking()
                .Where(x =>
                    x.CountryId == countryId &&
                    x.IsActive)
                .OrderBy(x => x.StateName)
                .Select(x => new
                {
                    stateId = x.StateId,
                    stateName = x.StateName
                })
                .ToListAsync();

            return Json(states);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDistrict(DistrictEditViewModel model)
        {
            int? adminId = HttpContext.Session.GetInt32("UserId");

            if (!adminId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter valid district details."
                });
            }

            var district = await _context.Districts.FirstOrDefaultAsync(x => x.DistrictId == model.DistrictId);

            if (district == null)
            {
                return Json(new
                {
                    success = false,
                    message = "District not found."
                });
            }

            model.DistrictName = model.DistrictName.Trim();
            model.DistrictCode = model.DistrictCode.Trim().ToUpperInvariant();

            // Validate selected State
            bool stateExists = await _context.States
                .AnyAsync(x =>
                    x.StateId == model.StateId &&
                    x.IsActive);

            if (!stateExists)
            {
                return Json(new
                {
                    success = false,
                    message = "Selected state is invalid or inactive."
                });
            }

            // Check duplicate District Code inside same State
            bool duplicateExists = await _context.Districts
                .AnyAsync(x =>
                    x.DistrictId != model.DistrictId &&
                    x.StateId == model.StateId &&
                    x.DistrictCode == model.DistrictCode);

            if (duplicateExists)
            {
                return Json(new
                {
                    success = false,
                    message = "This district code already exists for the selected state."
                });
            }

            district.StateId = model.StateId;
            district.DistrictName = model.DistrictName;
            district.DistrictCode = model.DistrictCode;

            district.ModifiedOn = DateTime.UtcNow;
            district.ModifiedBy = adminId.Value;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "District updated successfully."
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleDistrictStatus(int id)
        {
            int? adminId = HttpContext.Session.GetInt32("UserId");

            if (!adminId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "Session expired. Please login again."
                });
            }

            var district = await _context.Districts
                .FirstOrDefaultAsync(x => x.DistrictId == id);

            if (district == null)
            {
                return Json(new
                {
                    success = false,
                    message = "District not found."
                });
            }

            district.IsActive = !district.IsActive;

            district.ModifiedOn = DateTime.UtcNow;
            district.ModifiedBy = adminId.Value;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                isActive = district.IsActive,

                message = district.IsActive
                    ? "District activated successfully."
                    : "District deactivated successfully."
            });
        }

        #endregion

     
    }
}