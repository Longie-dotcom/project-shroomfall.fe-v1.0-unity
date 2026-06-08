using Assets.Core;
using Assets.Service;
using Contract;
using System.Collections.Generic;

namespace Assets.Utility
{
    public static class UILocalizationTable
    {
        #region Attributes
        private static Dictionary<string, Dictionary<string, string>> table = new()
        {
            {
                "popup.btn-ok", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "OK" },
                    { "vi-VN", "Đồng ý" }
                }
            },

            {
                "sign-up.btn-signup", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign Up" },
                    { "vi-VN", "Đăng ký" }
                }
            },
            {
                "sign-up.placeholder-email", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Email" },
                    { "vi-VN", "Email" }
                }
            },
            {
                "sign-up.placeholder-password", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Password" },
                    { "vi-VN", "Mật khẩu" }
                }
            },
            {
                "sign-up.placeholder-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Name" },
                    { "vi-VN", "Tên" }
                }
            },
            {
                "sign-up.header", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign Up" },
                    { "vi-VN", "Đăng ký" }
                }
            },
            {
                "sign-up.header-email", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Email Address" },
                    { "vi-VN", "Địa chỉ Email" }
                }
            },
            {
                "sign-up.header-password", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Password" },
                    { "vi-VN", "Mật khẩu" }
                }
            },
            {
                "sign-up.header-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Display Name" },
                    { "vi-VN", "Tên hiển thị" }
                }
            },
            {
                "sign-up.header-preferred-locale", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Preferred Language" },
                    { "vi-VN", "Ngôn ngữ ưa thích" }
                }
            },

            {
                "sign-in.btn-signin", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign In" },
                    { "vi-VN", "Đăng nhập" }
                }
            },
            {
                "sign-in.placeholder-email", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Email" },
                    { "vi-VN", "Email" }
                }
            },
            {
                "sign-in.placeholder-password", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Password" },
                    { "vi-VN", "Mật khẩu" }
                }
            },
            {
                "sign-in.header", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign In" },
                    { "vi-VN", "Đăng nhập" }
                }
            },
            {
                "sign-in.header-email", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Email Address" },
                    { "vi-VN", "Địa chỉ Email" }
                }
            },
            {
                "sign-in.header-password", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Password" },
                    { "vi-VN", "Mật khẩu" }
                }
            },

            {
                "setting-menu.label-screen-size", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Screen Size" },
                    { "vi-VN", "Kích thước màn hình" }
                }
            },

            {
                "session-registry.label-title", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Session Registry" },
                    { "vi-VN", "Danh sách phiên chơi" }
                }
            },
            {
                "session-registry.btn-list", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sessions" },
                    { "vi-VN", "Phiên chơi" }
                }
            },
            {
                "session-registry.btn-create", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Create" },
                    { "vi-VN", "Tạo mới" }
                }
            },
            {
                "session-entry.label-session", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Session" },
                    { "vi-VN", "Phiên" }
                }
            },
            {
                "session-entry.btn-load", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Load" },
                    { "vi-VN", "Tải" }
                }
            },

            {
                "session-create.btn-create", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Create Session" },
                    { "vi-VN", "Tạo phiên chơi" }
                }
            },

            {
                "main-menu.btn-steamauth", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Steam Authenticate" },
                    { "vi-VN", "Đăng nhập bằng Steam" }
                }
            },
            {
                "main-menu.btn-signin", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign In" },
                    { "vi-VN", "Đăng nhập" }
                }
            },
            {
                "main-menu.btn-signup", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign Up" },
                    { "vi-VN", "Đăng ký" }
                }
            },
            {
                "main-menu.btn-setting", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Settings" },
                    { "vi-VN", "Cài đặt" }
                }
            },
            {
                "main-menu.btn-quit", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Quit" },
                    { "vi-VN", "Thoát Game" }
                }
            },

            {
                "sign-up-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign Up UI" },
                    { "vi-VN", "Giao diện Đăng ký" }
                }
            },

            {
                "sign-in-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Sign In UI" },
                    { "vi-VN", "Giao diện Đăng nhập" }
                }
            },

            {
                "hud-setting-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Setting UI" },
                    { "vi-VN", "Giao diện Cài đặt Trong Game" }
                }
            },

            {
                "popup-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Popup UI" },
                    { "vi-VN", "Giao diện Thông báo" }
                }
            },

            {
                "inventory-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "HUD: Inventory UI" },
                    { "vi-VN", "HUD: Giao diện Túi đồ" }
                }
            },

            {
                "hud-utils-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "HUD: Utils UI" },
                    { "vi-VN", "HUD: Giao diện Tiện ích" }
                }
            },

            {
                "customize-character-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Customize Character UI" },
                    { "vi-VN", "Giao diện Tùy chỉnh Nhân vật" }
                }
            },

            {
                "cursor-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Cursor and Cursor Targets" },
                    { "vi-VN", "Con trỏ và Mục tiêu Con trỏ" }
                }
            },

            {
                "console-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "HUD: Console" },
                    { "vi-VN", "HUD: Bảng điều khiển" }
                }
            },

            {
                "main-menu-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Main Menu UI" },
                    { "vi-VN", "Giao diện Menu Chính" }
                }
            },

            {
                "setting-menu-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Setting Menu UI" },
                    { "vi-VN", "Giao diện Menu Cài đặt" }
                }
            },

            {
                "session-registry-binder.step-name", new Dictionary<string, string>
                {
                    { Constraint.DEFAULT_LOCALE, "Session Registry UI" },
                    { "vi-VN", "Giao diện Danh sách Phiên chơi" }
                }
            }
        };
        #endregion

        #region Properties
        #endregion

        #region Methods
        public static string Get(
            string key)
        {
            if (table.TryGetValue(key, out var localized))
            {
                var settingService = ServiceLocator.Get<SettingService>();

                // try current locale first
                if (localized.TryGetValue(settingService.GetCurrentLocale(), out var value))
                    return value;

                // fallback to default locale (optional but recommended)
                if (localized.TryGetValue(Constraint.DEFAULT_LOCALE, out var fallback))
                    return fallback;
            }

            return key; // fallback if missing key entirely
        }
        #endregion
    }
}