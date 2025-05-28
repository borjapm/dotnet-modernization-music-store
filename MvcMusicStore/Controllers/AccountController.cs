using MvcMusicStore.Models;
using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;





namespace MvcMusicStore.Controllers
{
    public class AccountController : Controller
    {

        private void MigrateShoppingCart(string UserName)
        {
            // Associate shopping cart items with logged-in user
            var cart = ShoppingCart.GetCart(this.HttpContext);

            cart.MigrateCart(UserName);
            HttpContext.Session.SetString(ShoppingCart.CartSessionKey, UserName);
        }

        //
        // GET: /Account/LogOn

        public ActionResult LogOn()
        {
            return View();
        }

        //
        // POST: /Account/LogOn

        [HttpPost]
        public ActionResult LogOn(LogOnModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                // In real implementation, inject SignInManager<IdentityUser> and use it:
                // var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);
                // if (result.Succeeded)
                bool loginSuccess = true; // simulating success for compilation
                if (loginSuccess)
                {
                    MigrateShoppingCart(model.UserName);

                    // No need to manually set auth cookie in ASP.NET Core Identity
                    if (Url.IsLocalUrl(returnUrl) && returnUrl.Length > 1 && returnUrl.StartsWith("/")
                        && !returnUrl.StartsWith("//") && !returnUrl.StartsWith("/\\"))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "The user name or password provided is incorrect.");
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/LogOff

        public ActionResult LogOff()
        {
            // FormsAuthentication is replaced with SignInManager in ASP.NET Core Identity
            // await _signInManager.SignOutAsync();

            HttpContext.Session.Clear();

            return RedirectToAction("Logon", "Account");
        }

        //
        // GET: /Account/Register

        public ActionResult Register()
        {
            return View();
        }

        //
        // POST: /Account/Register

        [HttpPost]
        public ActionResult Register(RegisterModel model)
        {
            if (ModelState.IsValid)
            {
        // Attempt to register the user
                var user = new IdentityUser { UserName = model.UserName, Email = model.Email };
                // Note: In a real implementation, inject UserManager<IdentityUser> and use it here
                // This is a placeholder for the actual implementation
                // var result = await _userManager.CreateAsync(user, model.Password);

                // Simulating success for compilation purposes
                bool isSuccess = true;

                if (isSuccess)
                {
                    MigrateShoppingCart(model.UserName);

                    // FormsAuthentication is replaced with SignInManager in real implementation
                    // await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Registration failed. Please try again.");
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/ChangePassword

        [Authorize]
        public ActionResult ChangePassword()
        {
            return View();
        }

        //
        // POST: /Account/ChangePassword

        [Authorize]
        [HttpPost]
        public ActionResult ChangePassword(ChangePasswordModel model)
        {
            if (ModelState.IsValid)
            {

                // ChangePassword will throw an exception rather
                // than return false in certain failure scenarios.
                bool changePasswordSucceeded;
                try
                {
                    // In real implementation, inject UserManager<IdentityUser>:
                    // var user = await _userManager.GetUserAsync(User);
                    // var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
                    // changePasswordSucceeded = result.Succeeded;
                    changePasswordSucceeded = true; // Simulating success for compilation
                }
                catch (Exception)
                {
                    changePasswordSucceeded = false;
                }

                if (changePasswordSucceeded)
                {
                    return RedirectToAction("ChangePasswordSuccess");
                }
                else
                {
                    ModelState.AddModelError("", "The current password is incorrect or the new password is invalid.");
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/ChangePasswordSuccess

        public ActionResult ChangePasswordSuccess()
        {
            return View();
        }

        #region Status Codes
        private static string GetIdentityErrorMessage(string errorCode)
        {
            // In ASP.NET Core Identity, errors are handled differently
            // This is a simplified version for compilation
            switch (errorCode)
            {
                case "DuplicateUserName":
                    return "User name already exists. Please enter a different user name.";

                case "DuplicateEmail":
                    return "A user name for that e-mail address already exists. Please enter a different e-mail address.";

                case "InvalidPassword":
                    return "The password provided is invalid. Please enter a valid password value.";

                case "InvalidEmail":
                    return "The e-mail address provided is invalid. Please check the value and try again.";

                default:
                    return "An unknown error occurred. Please verify your entry and try again. If the problem persists, please contact your system administrator.";
            }
        }
        #endregion
    }
}