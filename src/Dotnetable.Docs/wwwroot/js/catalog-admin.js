/**
 * Dotnetable Admin documentation catalog.
 *
 * MAINTENANCE RULE
 * ----------------
 * When you add/rename/remove an Admin page or change how a feature works:
 * 1) Update NavMenu.razor + AdminSearchCatalog.cs (existing rule)
 * 2) Update the matching entry in THIS file (section/page id, adminPath, purpose, howTo)
 *
 * Page ids are stable doc slugs (not always identical to admin routes).
 * adminPath mirrors the Blazor @page route for quick cross-reference.
 */
window.DOCS_ADMIN = {
  meta: {
    version: "1.0",
    sourceOfTruth: [
      "src/Dotnetable.Admin/Components/Layout/NavMenu.razor",
      "src/Dotnetable.Admin/Navigation/AdminSearchCatalog.cs",
      "src/Dotnetable.Admin/Components/Pages/**",
    ],
    maintenance: {
      title: {
        en: "Keep docs in sync with Admin",
        fa: "هم‌گام‌سازی مستندات با ادمین",
      },
      body: {
        en: "This static site is the human-readable guide for every Admin area. Treat documentation updates as part of the same change that touches Admin UI or business rules.",
        fa: "این سایت استاتیک، راهنمای خواندنی همه بخش‌های ادمین است. هر تغییری در UI یا منطق ادمین باید همان‌جا با به‌روزرسانی همین صفحات همراه باشد.",
      },
      items: [
        {
          en: "New menu item → add a page here and link it under the same section.",
          fa: "منوی جدید → صفحه جدید اینجا و لینک در همان بخش.",
        },
        {
          en: "Behavior change (e.g. inventory reservation) → rewrite purpose / how-to / tips.",
          fa: "تغییر رفتار (مثل رزرو موجودی) → بخش کارایی / نحوه کار / نکات را بازنویسی کنید.",
        },
        {
          en: "Removed feature → remove or mark the docs page so nobody follows stale steps.",
          fa: "حذف قابلیت → صفحه مستند را حذف یا به‌روز کنید تا کسی مسیر قدیمی را دنبال نکند.",
        },
      ],
    },
  },

  sections: [
    /* ───────────────────── Overview ───────────────────── */
    {
      id: "overview",
      title: { en: "Overview", fa: "نمای کلی" },
      summary: {
        en: "How the admin panel is organized and how to navigate it.",
        fa: "ساختار پنل ادمین و نحوه حرکت بین بخش‌ها.",
      },
      pages: [
        {
          id: "home",
          title: { en: "Welcome", fa: "خوش‌آمدید" },
          adminPath: "/",
          summary: {
            en: "Start here. Each docs page answers three questions: what is this screen, when do I need it, how do I click through it.",
            fa: "از اینجا شروع کنید. هر صفحه مستند سه سؤال را جواب می‌دهد: این صفحه چیست، کی به آن نیاز دارم، قدم‌به‌قدم چطور کار کنم.",
          },
          access: { en: "Any signed-in admin member", fa: "هر عضو ادمین واردشده" },
          purpose: [
            {
              en: "This site is the **operator manual** for Dotnetable Admin — same sections as the Admin menu, written in plain language (FA + EN).",
              fa: "این سایت **دفترچه راهنمای اپراتور** برای Dotnetable Admin است — همان بخش‌های منوی ادمین، با زبان ساده (فارسی + انگلیسی).",
            },
            {
              en: "When you forget a screen (classic example: **Inventory / Stock**), open that topic and read the example before clicking around blindly in Admin.",
              fa: "هر وقت صفحه‌ای یادتان رفت (مثال کلاسیک: **موجودی / Stock**)، همان موضوع را اینجا باز کنید و قبل از کلیک‌های سردرگم در ادمین، مثال را بخوانید.",
            },
            {
              en: "Switch language anytime with **FA / EN**. Search works on titles, admin paths, and keywords.",
              fa: "هر لحظه با **FA / EN** زبان را عوض کنید. جستجو روی عنوان، مسیر ادمین و کلمات کلیدی کار می‌کند.",
            },
          ],
          howTo: [
            {
              en: "In the sidebar, open the section that matches the Admin menu group (Catalog, Inventory, Finance, …).",
              fa: "در منوی کناری، بخشی هم‌نام گروه منوی ادمین را باز کنید (کاتالوگ، موجودی، مالی، …).",
            },
            {
              en: "On each page read in order: **In plain words** → **columns/example** (if any) → **Step by step**.",
              fa: "در هر صفحه به ترتیب بخوانید: **به زبان ساده** → **ستون‌ها/مثال** (اگر هست) → **قدم‌به‌قدم**.",
            },
            {
              en: "Use search for words like `stock`, `sku`, `wallet`, `کوپن`.",
              fa: "برای کلماتی مثل `stock`، `sku`، `کیف پول`، `کوپن` از جستجو استفاده کنید.",
            },
          ],
          tips: [
            {
              en: "Master-website members see cross-site selectors; site-scoped members only see their website.",
              fa: "اعضای سایت مستر انتخاب‌گر چندسایته می‌بینند؛ اعضای محدود به سایت فقط سایت خودشان را می‌بینند.",
            },
            {
              en: "Many screens are role-gated; if a menu item is missing, check Roles / Access Levels.",
              fa: "خیلی از صفحات با نقش محدود شده‌اند؛ اگر منو نیست، Roles و Access Levels را چک کنید.",
            },
          ],
          related: ["dashboard", "inbox", "members", "inventory-stock"],
          keywords: [
            { en: "guide start help", fa: "راهنما شروع کمک" },
          ],
        },
        {
          id: "dashboard",
          title: { en: "Dashboard", fa: "داشبورد" },
          adminPath: "/",
          summary: {
            en: "Landing page after login: open tasks, notifications, and store vs website context.",
            fa: "صفحه ورود بعد از لاگین: کارهای باز، اعلان‌ها و زمینه فروشگاه یا وب‌سایت.",
          },
          access: { en: "Any signed-in admin member", fa: "هر عضو ادمین واردشده" },
          purpose: [
            {
              en: "Shows a welcome header and whether you are on a Store-capable site or a pure Website.",
              fa: "خوش‌آمد و اینکه سایت شما فروشگاهی است یا فقط وب‌سایت محتوایی را نشان می‌دهد.",
            },
            {
              en: "Surfaces open operational queues (orders, bank payments, withdrawals) via the open-tasks panel.",
              fa: "صف‌های عملیاتی باز (سفارش، پرداخت بانکی، برداشت) را در پنل کارهای باز نشان می‌دهد.",
            },
            {
              en: "Lists recent activity/notifications with a shortcut to the full Inbox.",
              fa: "فعالیت‌ها و اعلان‌های اخیر را با میانبر به Inbox کامل نشان می‌دهد.",
            },
          ],
          howTo: [
            {
              en: "After login you land on `/`. Review chips for open tasks and unread notifications.",
              fa: "بعد از لاگین روی `/` هستید. چیپ‌های کارهای باز و اعلان‌های خوانده‌نشده را ببینید.",
            },
            {
              en: "Click the inbox chip or “Open inbox” to work through tasks and alerts.",
              fa: "روی چیپ Inbox یا «Open inbox» بزنید تا کارها و هشدارها را انجام دهید.",
            },
            {
              en: "Use the global header search (Admin) or this docs search to jump to a module.",
              fa: "از جستجوی هدر ادمین یا جستجوی همین مستندات به ماژول موردنظر بروید.",
            },
          ],
          tips: [
            {
              en: "Dashboard is a hub, not a full report center; deep work happens in each module.",
              fa: "داشبورد هاب است نه مرکز گزارش کامل؛ کار اصلی داخل هر ماژول انجام می‌شود.",
            },
          ],
          related: ["inbox", "staff-tasks", "orders", "payments", "withdrawals"],
        },
        {
          id: "inbox",
          title: { en: "Inbox", fa: "صندوق ورودی" },
          adminPath: "/inbox",
          summary: {
            en: "Combined open tasks and notifications in one place.",
            fa: "ترکیب کارهای باز و اعلان‌ها در یک صفحه.",
          },
          purpose: [
            {
              en: "Central place for operational to-dos generated by the system (payments to review, support, etc.).",
              fa: "مرکز کارهای عملیاتی تولیدشده توسط سیستم (پرداخت برای بررسی، پشتیبانی و …).",
            },
            {
              en: "Also holds member notifications so you do not miss alerts.",
              fa: "اعلان‌های عضو را هم نگه می‌دارد تا هشداری از دست نرود.",
            },
          ],
          howTo: [
            {
              en: "Open `/inbox` from the nav or dashboard chip.",
              fa: "از منو یا چیپ داشبورد `/inbox` را باز کنید.",
            },
            {
              en: "Work open tasks first; each task usually deep-links to the related admin screen.",
              fa: "اول کارهای باز را انجام دهید؛ معمولاً هر کار به صفحه ادمین مرتبط لینک می‌شود.",
            },
            {
              en: "Mark or open notifications so unread counts drop on the dashboard.",
              fa: "اعلان‌ها را باز/خوانده کنید تا شمارنده خوانده‌نشده داشبورد کم شود.",
            },
          ],
          related: ["notifications", "dashboard", "staff-tasks"],
        },
        {
          id: "staff-tasks",
          title: { en: "My tasks", fa: "کارهای من" },
          adminPath: "/tasks",
          summary: {
            en: "Personal to-dos you create for yourself or, with **tasks.manage**, assign to colleagues on the same website. Link a task to an order, warehouse in/out, return, payment, or refund.",
            fa: "کارهای شخصی که برای خودتان می‌سازید یا با دسترسی **مدیر تسک** (`tasks.manage`) به همکاران همان وب‌سایت می‌سپارید. می‌توانید تسک را به سفارش، ورود/خروج انبار، برگشت، پرداخت یا استرداد وصل کنید.",
          },
          access: {
            en: "`tasks.view` to open the page and create tasks for yourself. `tasks.manage` to assign to any active colleague on the same website and see everyone’s tasks.",
            fa: "`tasks.view` برای دیدن صفحه و ساخت تسک برای خودتان. `tasks.manage` برای سپردن کار به هر همکار فعال همان وب‌سایت و دیدن همه تسک‌ها.",
          },
          purpose: [
            {
              en: "Staff-created work items, separate from system queues in Inbox (bank payments, fulfillment, …).",
              fa: "کارهایی که خودِ پرسنل ثبت می‌کنند؛ جدا از صف‌های سیستمی Inbox (پرداخت بانکی، آماده‌سازی سفارش و …).",
            },
            {
              en: "Optional link to an existing record: order, warehouse inbound/outbound/transfer/return/count/adjustment, customer RMA, payment, or refund.",
              fa: "اختیاری: وصل به رکورد موجود — سفارش، ورود/خروج/انتقال/برگشت/شمارش/اصلاح انبار، درخواست برگشت مشتری، پرداخت یا استرداد.",
            },
          ],
          howTo: [
            {
              en: "Open **My tasks** (`/tasks`). Click **New task**, fill title (and optional due date / description).",
              fa: "**کارهای من** (`/tasks`) را باز کنید. **New task**، عنوان (و در صورت نیاز موعد / توضیح) را پر کنید.",
            },
            {
              en: "Without task-manager permission the assignee is always you. With `tasks.manage`, pick any colleague on this website.",
              fa: "بدون دسترسی مدیر تسک، مسئول همیشه خودتان هستید. با `tasks.manage` می‌توانید هر همکار همین وب‌سایت را انتخاب کنید.",
            },
            {
              en: "Under **Related to**, pick the record type then search by number (order no., stock document no., return id, …).",
              fa: "در **Related to** نوع رکورد را انتخاب کنید و با شماره جستجو کنید (شماره سفارش، سند انبار، شناسه برگشت و …).",
            },
            {
              en: "You can also start a task from an **order**, **stock document**, or **customer return** page — the related record is pre-filled.",
              fa: "از صفحه **سفارش**، **سند انبار** یا **برگشت مشتری** هم می‌توانید تسک بسازید؛ رکورد مرتبط از قبل پر می‌شود.",
            },
            {
              en: "Use **Start** / **Done** on your row. Open the row (or the details icon) for the full description and to **add updates** when something new happens. Task managers (and the creator) can edit or delete.",
              fa: "روی ردیف **Start** / **Done**. برای متن کامل و **ثبت به‌روزرسانی** وقتی اتفاق جدیدی افتاد، ردیف یا آیکون جزئیات را باز کنید. مدیر تسک و سازنده می‌توانند ویرایش یا حذف کنند.",
            },
          ],
          tips: [
            {
              en: "With warehouse access the page has two tabs: **Staff tasks** and **Warehouse picks** (Submitted / Ready to pick).",
              fa: "اگر دسترسی انبار دارید صفحه دو تب دارد: **تسک‌های پرسنل** و **برداشت انبار** (Submitted / Ready to pick).",
            },
            {
              en: "Master users pick the website first; assignees must belong to that website (you may still assign to yourself).",
              fa: "کاربر مستر اول وب‌سایت را انتخاب می‌کند؛ مسئول باید عضو همان سایت باشد (واگذاری به خودتان همیشه مجاز است).",
            },
            {
              en: "Grant `tasks.manage` on Access Levels to a team lead. Administrators already have every permission.",
              fa: "به سرپرست تیم در Access Levels مقدار `tasks.manage` بدهید. Administrators همه دسترسی‌ها را دارند.",
            },
          ],
          related: ["inbox", "dashboard", "warehouse-tasks", "orders", "stock-documents", "customer-returns"],
        },
        {
          id: "notifications",
          title: { en: "Notifications", fa: "اعلان‌ها" },
          adminPath: "/notifications",
          summary: {
            en: "Notification history for the signed-in admin member.",
            fa: "تاریخچه اعلان‌ها برای عضو ادمین واردشده.",
          },
          purpose: {
            en: "Dedicated list of admin notifications (separate from full inbox task queues when you only need alerts).",
            fa: "فهرست اختصاصی اعلان‌های ادمین (جدا از صف کارهای Inbox وقتی فقط هشدار می‌خواهید).",
          },
          howTo: [
            {
              en: "Open Notifications from the nav.",
              fa: "اعلان‌ها را از منو باز کنید.",
            },
            {
              en: "Review unread items and open the linked resource when available.",
              fa: "موارد خوانده‌نشده را ببینید و در صورت وجود لینک، منبع مرتبط را باز کنید.",
            },
          ],
          related: ["inbox"],
        },
      ],
    },

    /* ───────────────────── Users ───────────────────── */
    {
      id: "users",
      title: { en: "User management", fa: "مدیریت کاربران" },
      summary: {
        en: "Admin members, storefront customers, roles, policies, login logs.",
        fa: "اعضای ادمین، مشتریان فروشگاه، نقش‌ها، سیاست‌ها و لاگ ورود.",
      },
      pages: [
        {
          id: "members",
          title: { en: "Members", fa: "اعضا (ادمین)" },
          adminPath: "/members",
          summary: {
            en: "People who can sign into the Admin panel (staff / operators).",
            fa: "افرادی که می‌توانند وارد پنل ادمین شوند (کارکنان / اپراتورها).",
          },
          access: { en: "MembersView (+ edit/insert policies as configured)", fa: "MembersView (ویرایش/ایجاد طبق سیاست)" },
          purpose: [
            {
              en: "Create and manage admin-side accounts (not storefront customers).",
              fa: "ایجاد و مدیریت حساب‌های سمت ادمین (نه مشتریان فروشگاه).",
            },
            {
              en: "Assign access via policies/roles so each person only sees allowed menus.",
              fa: "از طریق سیاست/نقش دسترسی بدهید تا هر نفر فقط منوهای مجاز را ببیند.",
            },
          ],
          howTo: [
            {
              en: "Open Members → list shows staff for your scope (master may see more).",
              fa: "Members را باز کنید → فهرست کارکنان در محدوده شما (مستر ممکن است بیشتر ببیند).",
            },
            {
              en: "Create a member, set credentials/profile, and attach the correct policy/roles.",
              fa: "عضو بسازید، مشخصات/ورود را تنظیم کنید و سیاست/نقش درست را وصل کنید.",
            },
            {
              en: "Disable rather than delete when someone leaves, if you need audit continuity.",
              fa: "اگر ردگیری لازم است، به‌جای حذف، حساب را غیرفعال کنید.",
            },
          ],
          tips: [
            {
              en: "Do not confuse Members (admin) with Clients/Customers (storefront buyers).",
              fa: "Members (ادمین) را با Clients/Customers (خریدار فروشگاه) اشتباه نگیرید.",
            },
          ],
          related: ["clients", "policies", "roles", "login-logs", "my-account"],
        },
        {
          id: "my-account",
          title: { en: "My account (own profile & photo)", fa: "حساب من (پروفایل و عکس خودم)" },
          adminPath: "/my/account",
          summary: {
            en: "Every signed-in admin member edits their own photo, name, phone and password — no special permission needed.",
            fa: "هر عضو واردشده ادمین عکس، نام، تلفن و رمز عبور خودش را ویرایش می‌کند — بدون نیاز به دسترسی خاص.",
          },
          access: { en: "Any signed-in member (only ever changes their own account)", fa: "هر عضو واردشده (فقط حساب خودش را تغییر می‌دهد)" },
          howTo: [
            {
              en: "Click your name at the top right → **My account**.",
              fa: "روی نام خود در بالا سمت راست بزنید ← **My account**.",
            },
            {
              en: "**Upload photo** saves the image straight away (JPG/PNG/WebP/GIF, up to 5 MB, resized to 512 px). Members with `media.view` can also pick an image from the media library. **Remove** clears it.",
              fa: "**Upload photo** عکس را فوراً ذخیره می‌کند (JPG/PNG/WebP/GIF تا ۵ مگابایت، با عرض ۵۱۲ پیکسل). اعضایی که `media.view` دارند می‌توانند از کتابخانه رسانه هم انتخاب کنند. **Remove** عکس را پاک می‌کند.",
            },
            {
              en: "Edit name, phone and gender and press **Save**. Username and email can only be changed by an administrator under Members.",
              fa: "نام، تلفن و جنسیت را ویرایش و **Save** را بزنید. نام کاربری و ایمیل فقط توسط مدیر در بخش Members قابل تغییر است.",
            },
            {
              en: "**Change password** needs your current password; the new one must pass the password policy.",
              fa: "**Change password** رمز فعلی را می‌خواهد و رمز جدید باید با سیاست رمز عبور سازگار باشد.",
            },
          ],
          tips: [
            {
              en: "The photo is public: it appears in the \"About the author\" box under your posts (unless your author profile sets its own photo) and next to your staff replies to comments. It also shows in the admin header.",
              fa: "عکس عمومی است: در کادر «درباره نویسنده» زیر پست‌های شما (مگر پروفایل نویسنده عکس جداگانه داشته باشد) و کنار پاسخ‌های شما به نظرات نمایش داده می‌شود. در هدر ادمین هم دیده می‌شود.",
            },
            {
              en: "Administrators with `members.edit` can also set another member's photo on the member's edit page.",
              fa: "مدیرانی که `members.edit` دارند می‌توانند عکس عضو دیگری را هم در صفحه ویرایش آن عضو تنظیم کنند.",
            },
            {
              en: "The website needs an active file storage (Media → Storage) for uploads to work.",
              fa: "برای کار کردن آپلود، سایت باید یک فضای ذخیره‌سازی فعال داشته باشد (Media → Storage).",
            },
          ],
          related: ["members", "content-authors"],
        },
        {
          id: "clients",
          title: { en: "Customers (Clients)", fa: "مشتریان" },
          adminPath: "/clients",
          summary: {
            en: "Storefront / website customers: profiles, addresses, wallet linkage.",
            fa: "مشتریان فروشگاه/وب‌سایت: پروفایل، آدرس، ارتباط با کیف پول.",
          },
          purpose: [
            {
              en: "Manage end-users who shop or register on the public site.",
              fa: "مدیریت کاربران نهایی که در سایت عمومی خرید یا ثبت‌نام می‌کنند.",
            },
            {
              en: "Master view can span all websites; site operators see their own customers.",
              fa: "نمای مستر می‌تواند همه سایت‌ها را ببیند؛ اپراتور سایت فقط مشتریان خودش را می‌بیند.",
            },
          ],
          howTo: [
            {
              en: "Open Customers → search/filter the grid.",
              fa: "Customers را باز کنید → در گرید جستجو/فیلتر کنید.",
            },
            {
              en: "Create or edit a client profile; maintain addresses used at checkout.",
              fa: "پروفایل مشتری را بسازید یا ویرایش کنید؛ آدرس‌های تسویه را نگه دارید.",
            },
            {
              en: "From wallet-related flows you may jump to client wallet detail when finance features are enabled.",
              fa: "در جریان‌های مالی در صورت فعال بودن، به جزئیات کیف پول مشتری بروید.",
            },
          ],
          related: ["members", "orders", "withdrawals", "wallet-detail"],
        },
        {
          id: "policies",
          title: { en: "Access levels (Policies)", fa: "سطح دسترسی (سیاست‌ها)" },
          adminPath: "/policies",
          summary: {
            en: "Named permission bundles assigned to members (what menus/actions they can use).",
            fa: "بسته‌های مجوز نام‌دار که به اعضا داده می‌شود (کدام منو/عمل).",
          },
          purpose: {
            en: "Policies group fine-grained role keys (view/edit products, payments, etc.) into reusable access levels.",
            fa: "سیاست‌ها کلیدهای نقش ریز (مشاهده/ویرایش محصول، پرداخت و …) را در سطوح قابل‌استفاده دوباره جمع می‌کنند.",
          },
          howTo: [
            {
              en: "Open Access Levels → create a policy for a job function (e.g. Content Editor, Finance).",
              fa: "Access Levels را باز کنید → برای یک نقش شغلی (مثلاً ادیتور محتوا، مالی) سیاست بسازید.",
            },
            {
              en: "Toggle the permission keys required, save, then assign the policy to members.",
              fa: "کلیدهای مجوز لازم را روشن کنید، ذخیره کنید، سپس سیاست را به اعضا بدهید.",
            },
            {
              en: "The **Administrators** policy is kept in sync with the role catalog on Admin startup: any new permission key is granted automatically. Other policies are not changed.",
              fa: "سیاست **Administrators** در استارت ادمین با کاتالوگ نقش‌ها هم‌گام می‌شود: هر کلید مجوز جدید خودکار به آن اضافه می‌شود. سیاست‌های دیگر عوض نمی‌شوند.",
            },
          ],
          tips: [
            {
              en: "Prefer least privilege: grant view without edit when possible.",
              fa: "حداقل دسترسی: تا جای ممکن view بدون edit بدهید.",
            },
            {
              en: "Fresh install and each new website seed ready-made policies: **Users** (customers), **Warehouse staff**, **Sales staff**, **Finance staff**, **HR staff**. Assign a member to one of these instead of picking role keys by hand.",
              fa: "نصب تازه و هر وب‌سایت جدید سیاست‌های آماده می‌سازد: **Users** (مشتری)، **Warehouse staff**، **Sales staff**، **Finance staff**، **HR staff**. عضو را به یکی از این‌ها وصل کنید به‌جای انتخاب دستی نقش‌ها.",
            },
          ],
          related: ["roles", "members"],
        },
        {
          id: "roles",
          title: { en: "Roles", fa: "نقش‌ها" },
          adminPath: "/roles",
          summary: {
            en: "Super-admin catalog of role keys used by policies and authorization.",
            fa: "کاتالوگ کلید نقش‌ها (سوپرادمین) که سیاست‌ها و احراز از آن استفاده می‌کنند.",
          },
          access: { en: "Super admin / master only", fa: "فقط سوپرادمین / مستر" },
          purpose: {
            en: "Defines the building blocks of authorization. Day-to-day staff usually get Policies, not raw role editing.",
            fa: "اجزای پایه مجوزدهی را تعریف می‌کند. کار روزمره معمولاً با Policies است نه ویرایش خام نقش.",
          },
          howTo: [
            {
              en: "Only on master: open Roles to review or maintain role definitions.",
              fa: "فقط روی مستر: Roles را برای مرور یا نگهداری تعریف نقش‌ها باز کنید.",
            },
            {
              en: "After changing roles, revisit Policies that reference them and re-test member logins.",
              fa: "بعد از تغییر نقش‌ها، سیاست‌های وابسته را بازبینی و ورود اعضا را تست کنید.",
            },
            {
              en: "Staff packs: warehouse (view/receive/issue/approve/post), sales (orders + payments.verify), finance (refunds, wallets, GL), HR (employees + payroll).",
              fa: "بسته پرسنل: انبار (مشاهده/دریافت/صدور/تأیید/ثبت)، فروش (سفارش + تأیید پرداخت)، مالی (استرداد، کیف پول، دفترکل)، منابع انسانی (کارمند + حقوق).",
            },
          ],
          related: ["policies", "members"],
        },
        {
          id: "login-logs",
          title: { en: "Login logs", fa: "لاگ ورود" },
          adminPath: "/login-logs",
          summary: {
            en: "Audit trail of admin sign-in attempts and related security events.",
            fa: "ردپای تلاش‌های ورود ادمین و رویدادهای امنیتی مرتبط.",
          },
          purpose: {
            en: "Investigate suspicious access, failed passwords, or confirm who signed in when.",
            fa: "بررسی دسترسی مشکوک، رمز ناموفق، یا تأیید اینکه چه کسی چه زمانی وارد شده.",
          },
          howTo: [
            {
              en: "Open Login Logs and filter by date/member when investigating an incident.",
              fa: "Login Logs را باز کنید و هنگام بررسی حادثه بر اساس تاریخ/عضو فیلتر کنید.",
            },
            {
              en: "Failed attempts with an unknown username are stored without a website (blank in the Website column). Do not use WebsiteID 0 — that value is not a site and the foreign key rejects it.",
              fa: "تلاش‌های ناموفق با نام کاربری ناشناس بدون وب‌سایت ذخیره می‌شوند (ستون Website خالی). WebsiteID صفر نگذارید؛ چنین سایتی وجود ندارد و کلید خارجی رد می‌کند.",
            },
          ],
          related: ["members", "settings"],
        },
      ],
    },

    /* ───────────────────── Website ───────────────────── */
    {
      id: "website",
      title: { en: "Website", fa: "وب‌سایت" },
      summary: {
        en: "Multi-site management, SEO, scripts, IP allowlist, languages, API keys.",
        fa: "مدیریت چندسایته، SEO، اسکریپت، IP، زبان‌ها و کلید API.",
      },
      pages: [
        {
          id: "websites",
          title: { en: "Websites", fa: "وب‌سایت‌ها" },
          adminPath: "/websites",
          summary: {
            en: "Super-admin list of all websites/stores hosted on this Dotnetable instance.",
            fa: "فهرست همه وب‌سایت‌ها/فروشگاه‌های این نمونه Dotnetable (سوپرادمین).",
          },
          access: { en: "Super admin / master only", fa: "فقط سوپرادمین / مستر" },
          purpose: [
            {
              en: "Create and configure websites (domains, defaults, shop capability).",
              fa: "ایجاد و پیکربندی وب‌سایت‌ها (دامنه، پیش‌فرض‌ها، قابلیت فروشگاه).",
            },
            {
              en: "Master website (often id 1) is special for cross-site administration.",
              fa: "وب‌سایت مستر (معمولاً id=1) برای مدیریت بین‌سایتی خاص است.",
            },
          ],
          howTo: [
            {
              en: "Open Websites → create or edit a site.",
              fa: "Websites را باز کنید → سایت بسازید یا ویرایش کنید.",
            },
            {
              en: "Set identity fields and operational defaults, then configure languages/SEO under Website submenu for that context.",
              fa: "هویت و پیش‌فرض‌های عملیاتی را بگذارید؛ بعد زبان/SEO را از زیرمنوی Website همان زمینه تنظیم کنید.",
            },
            {
              en: "Set **Product code prefix** (1–3 letters, default `DN`) so products are addressed as `DN-{ProductID}` on invoices and storefront URLs.",
              fa: "**پیشوند کد کالا** (۱–۳ حرف، پیش‌فرض `DN`) را بگذارید تا کالاها به شکل `DN-{ProductID}` در فاکتور و آدرس فروشگاه قابل آدرس‌دهی باشند.",
            },
            {
              en: "Under **Tax & seller registration**, set tax flags and **Report offline / social orders to tax by default** (when off, Instagram/WhatsApp admin orders default to excluded from VAT filings; each order can override).",
              fa: "در **مالیات و ثبت فروشنده**، پرچم‌های مالیات و **اعلام پیش‌فرض سفارش‌های آفلاین/اجتماعی به مالیات** را تنظیم کنید (اگر خاموش باشد، سفارش‌های اینستاگرام/واتساپ ادمین پیش‌فرض از VAT خارج‌اند؛ هر سفارش override دارد).",
            },
            {
              en: "Changing a site from blog to store does not delete its posts or pages. Copy that data to another website from `/websites/copy-content`. The source stays.",
              fa: "تبدیل سایت از وبلاگ به فروشگاه نوشته‌ها و صفحه‌ها را پاک نمی‌کند. همان داده را از `/websites/copy-content` روی سایت دیگر کپی کنید. مبدأ می‌ماند.",
            },
          ],
          related: ["website-seo", "website-languages", "website-api-key", "website-content-copy", "orders", "tax"],
        },
        {
          id: "website-content-copy",
          title: { en: "Copy website content", fa: "کپی محتوای وب‌سایت" },
          adminPath: "/websites/copy-content",
          access: { en: "Super admin / master only", fa: "فقط سوپرادمین / مستر" },
          summary: {
            en: "Copy posts, pages, and catalog rows from one website onto another without deleting the source.",
            fa: "نوشته‌ها، صفحه‌ها و ردیف‌های کاتالوگ را از یک وب‌سایت به وب‌سایت دیگر کپی می‌کند و مبدأ را حذف نمی‌کند.",
          },
          purpose: [
            {
              en: "A blog can later become a store. Website 1 copies the data that was already entered.",
              fa: "یک وبلاگ بعداً می‌تواند فروشگاه شود. سایت ۱ داده‌ای را که قبلاً وارد شده کپی می‌کند.",
            },
          ],
          howTo: [
            {
              en: "Choose the source and the target, then copy. On a platform, products and product categories are copied only when the target is website 1.",
              fa: "مبدأ و مقصد را انتخاب کنید و کپی کنید. در حالت پلتفرم، کالا و دسته محصول فقط وقتی کپی می‌شوند که مقصد سایت ۱ باشد.",
            },
          ],
          related: ["websites", "posts", "catalog-categories"],
        },
        {
          id: "website-ips",
          title: { en: "IP whitelist", fa: "لیست سفید IP" },
          adminPath: "/website/ips",
          summary: {
            en: "Restrict sensitive admin/API access by IP when configured.",
            fa: "محدودکردن دسترسی حساس ادمین/API بر اساس IP (در صورت پیکربندی).",
          },
          purpose: {
            en: "Extra security layer: only listed IPs may reach certain endpoints for the website.",
            fa: "لایه امنیتی اضافه: فقط IPهای لیست‌شده به برخی endpointهای سایت برسند.",
          },
          howTo: [
            {
              en: "Add office/VPN IPs carefully; a wrong list can lock operators out.",
              fa: "IP دفتر/VPN را با دقت اضافه کنید؛ لیست اشتباه اپراتور را قفل می‌کند.",
            },
            {
              en: "Keep at least one known-good admin path before enabling strict enforcement.",
              fa: "قبل از اعمال سخت‌گیرانه، حداقل یک مسیر ادمین مطمئن نگه دارید.",
            },
          ],
          tips: [
            {
              en: "Dynamic home IPs break allowlists — prefer stable egress or VPN.",
              fa: "IP خانگی پویا لیست سفید را می‌شکند — egress ثابت یا VPN بهتر است.",
            },
          ],
          related: ["websites", "settings"],
        },
        {
          id: "website-scripts",
          title: { en: "Scripts", fa: "اسکریپت‌ها" },
          adminPath: "/website/scripts",
          summary: {
            en: "Custom head/body scripts (analytics, pixels, widgets) per website.",
            fa: "اسکریپت‌های سفارشی head/body (آنالیتیکس، پیکسل، ویجت) per سایت.",
          },
          purpose: {
            en: "Inject third-party or custom JS/CSS snippets without redeploying the frontend theme.",
            fa: "تزریق JS/CSS شخص‌ثالث یا سفارشی بدون redeploy تم فرانت.",
          },
          howTo: [
            {
              en: "Create a script entry, choose placement, paste trusted content, enable it.",
              fa: "ورودی اسکریپت بسازید، محل درج را انتخاب کنید، محتوای معتبر بچسبانید و فعال کنید.",
            },
            {
              en: "Verify on the storefront after save (cache/CDN may delay visibility).",
              fa: "بعد از ذخیره روی استورفرانت چک کنید (کش/CDN ممکن است تأخیر بدهد).",
            },
          ],
          tips: [
            {
              en: "Never paste untrusted scripts — XSS risk on the public site.",
              fa: "اسکریپت نامعتبر نگذارید — خطر XSS روی سایت عمومی.",
            },
          ],
          related: ["website-seo", "themes"],
        },
        {
          id: "website-seo",
          title: { en: "SEO settings", fa: "تنظیمات SEO" },
          adminPath: "/website/seo",
          summary: {
            en: "Site-level SEO defaults: titles, meta, indexing helpers.",
            fa: "پیش‌فرض‌های SEO سطح سایت: عنوان، متا، کمک‌های ایندکس.",
          },
          purpose: {
            en: "Configure search-engine facing defaults for the website (complemented by page/post SEO fields).",
            fa: "پیکربندی پیش‌فرض‌های موتور جستجو برای سایت (مکمل فیلدهای SEO صفحه/پست).",
          },
          howTo: [
            {
              en: "Open SEO Settings and fill default title/description patterns and related options.",
              fa: "SEO Settings را باز کنید و الگوی عنوان/توضیح پیش‌فرض و گزینه‌های مرتبط را پر کنید.",
            },
            {
              en: "Save, then spot-check a public page’s meta tags.",
              fa: "ذخیره کنید و متای یک صفحه عمومی را نمونه چک کنید.",
            },
            {
              en: "IndexNow: turn on “Submit changed URLs with IndexNow”, generate or paste a key (8–128 letters, digits, or dashes), and save. The storefront serves https://{website-address}/{key}.txt. Saving a published page, post, or product then submits that URL to api.indexnow.org, which Bing, Yandex, Naver, Seznam, and Yep share. Drafts are not sent. Google does not use IndexNow; it discovers URLs from sitemap.xml. Google’s Indexing API is only for job postings and livestreams, so it is not wired up for pages, posts, or products.",
              fa: "IndexNow: گزینه «Submit changed URLs with IndexNow» را روشن کنید، یک کلید بسازید یا بچسبانید (۸ تا ۱۲۸ حرف، رقم یا خط تیره) و ذخیره کنید. فروشگاه فایل https://{website-address}/{key}.txt را خودش سرو می‌کند. ذخیره صفحه، پست یا محصول منتشرشده همان URL را به api.indexnow.org می‌فرستد و بینگ، یاندکس، نیور، سزنم و Yep آن را با هم می‌گیرند. پیش‌نویس ارسال نمی‌شود. گوگل IndexNow ندارد و URLها را از sitemap.xml پیدا می‌کند. Indexing API گوگل فقط برای آگهی شغل و پخش زنده است و برای صفحه، پست و محصول وصل نشده.",
            },
          ],
          related: ["pages", "posts", "website-social"],
        },
        {
          id: "website-social",
          title: { en: "Social links", fa: "لینک‌های اجتماعی" },
          adminPath: "/website/social",
          summary: {
            en: "Profile URLs for social networks shown on the storefront/theme.",
            fa: "آدرس پروفایل شبکه‌های اجتماعی برای نمایش در استورفرانت/تم.",
          },
          purpose: {
            en: "Central place to maintain Instagram, X, LinkedIn, etc. without hardcoding in templates.",
            fa: "نگهداری مرکزی اینستاگرام، X، لینکدین و … بدون هاردکد در قالب.",
          },
          howTo: [
            {
              en: "Add or edit social rows with the correct absolute URLs.",
              fa: "ردیف‌های اجتماعی را با URL مطلق درست اضافه/ویرایش کنید.",
            },
          ],
          related: ["website-seo", "menus", "website-contact-info", "website-social-publish"],
        },
        {
          id: "website-social-publish",
          title: { en: "Social publishing", fa: "انتشار در شبکه‌ها" },
          adminPath: "/website/social-accounts",
          summary: {
            en: "Instagram, Telegram, and X channels used when a post or product is sent. A website can keep more than one of each, named for a language or a purpose.",
            fa: "کانال‌های اینستاگرام، تلگرام و X برای ارسال پست یا محصول. هر وب‌سایت می‌تواند برای زبان یا کارکرد متفاوت بیش از یکی از هر کدام داشته باشد.",
          },
          purpose: {
            en: "Keep the API tokens off the post and product lists. The send button stays on those lists.",
            fa: "توکن API از فهرست پست و محصول جداست. دکمه ارسال روی همان فهرست‌ها می‌ماند.",
          },
          howTo: [
            {
              en: "Open Website → Social publishing. Each network has its own form. Give the channel a name and, if you want, a content language, then check and save. Add another channel for a different language or purpose. Show steps is closed until you open it.",
              fa: "Website → Social publishing را باز کنید. هر شبکه فرم خودش را دارد. برای کانال یک نام و در صورت نیاز زبان محتوا بگذارید و ذخیره کنید. برای زبان یا کارکرد دیگر کانال دیگری اضافه کنید. «Show steps» تا وقتی بازش نکنید بسته است.",
            },
            {
              en: "If a post or product row is sent while none of the three accounts is saved, confirm the message and the admin opens this page.",
              fa: "اگر پست یا محصولی را بفرستید و هیچ‌کدام از سه حساب ذخیره نشده باشد، پیام تأیید می‌آید و با تأیید همین صفحه باز می‌شود.",
            },
            {
              en: "Outbound proxy tab: save an https Cloudflare Worker origin when the server cannot reach the social APIs. Empty means a direct call. Deploy the worker script from that tab again if Telegram Check and save fails. Instagram still fetches photo URLs itself.",
              fa: "تب Outbound proxy: اگر سرور به API شبکه‌ها نمی‌رسد، آدرس https ورکر Cloudflare را ذخیره کنید. خالی یعنی تماس مستقیم. اگر Check and save تلگرام خطا داد، اسکریپت همان تب را دوباره روی ورکر منتشر کنید. اینستاگرام هنوز عکس را خودش از نشانی عمومی می‌گیرد.",
            },
            {
              en: "Public links tab: set the site address and optional short paths ending in {slug}. Empty paths stay Blog/Post/{slug}, page/{slug}, Shop/Product/{slug}, and Blog/Category/{slug}. The caption keeps its text. A blank line, then the URL, then a blank line, then the hashtags. The storefront redirects a short path to the real page.",
              fa: "تب Public links: آدرس سایت و مسیر کوتاه را که به {slug} ختم می‌شود تنظیم کنید. مسیر خالی همان Blog/Post/{slug}، page/{slug}، Shop/Product/{slug} و Blog/Category/{slug} می‌ماند. متن خلاصه می‌ماند. یک سطر خالی، بعد آدرس، بعد یک سطر خالی، بعد هشتگ‌ها. فروشگاه مسیر کوتاه را به صفحه واقعی هدایت می‌کند.",
            },
            {
              en: "The send window shows the final message. Edit that box if you want to add something; what you leave there is what is sent. “Shorten the site link” replaces the long address with /l/{code}. Manage those codes under Website → Short links. Changing the destination does not change the code. The public site asks the admin API for the real address and redirects.",
              fa: "پنجره ارسال متن نهایی را نشان می‌دهد. اگر چیزی می‌خواهید اضافه کنید همان جعبه را ویرایش کنید؛ همان متن فرستاده می‌شود. «کوتاه کردن لینک سایت» آدرس بلند را با /l/{code} عوض می‌کند. این کدها در Website → Short links مدیریت می‌شوند. عوض کردن مقصد، کد را عوض نمی‌کند. سایت عمومی آدرس اصلی را از API ادمین می‌گیرد و هدایت می‌کند.",
            },
          ],
          related: ["posts", "products", "website-social", "website-short-links"],
        },
        {
          id: "website-short-links",
          title: { en: "Short links", fa: "لینک‌های کوتاه" },
          adminPath: "/website/short-links",
          summary: {
            en: "Stable /l/{code} addresses for this website. The public site resolves the code here and redirects.",
            fa: "آدرس‌های پایدار /l/{code} برای همین وب‌سایت. سایت عمومی کد را از اینجا می‌گیرد و هدایت می‌کند.",
          },
          purpose: {
            en: "Keep a short code when the real page address changes, and keep social captions short when a Persian path is escaped.",
            fa: "کد کوتاه وقتی آدرس واقعی عوض می‌شود ثابت می‌ماند، و متن شبکه اجتماعی وقتی مسیر فارسی اسکیپ می‌شود کوتاه می‌ماند.",
          },
          howTo: [
            {
              en: "Open Website → Short links. Enter any page path, such as /page/about or /Shop/Product/mug, or any full http or https address. The send window can also create one when “Shorten the site link” is ticked.",
              fa: "Website → Short links را باز کنید. مسیر هر صفحه را وارد کنید، مثل /page/about یا /Shop/Product/mug، یا هر آدرس کامل http یا https. پنجره ارسال هم با تیک «کوتاه کردن لینک سایت» یکی می‌سازد.",
            },
            {
              en: "Edit the destination to point the same code somewhere else. Delete removes the code. The public path is /l/{code} on the site address from Public links.",
              fa: "مقصد را ویرایش کنید تا همان کد جای دیگری برود. حذف، کد را برمی‌دارد. مسیر عمومی /l/{code} روی آدرس سایت در تب Public links است.",
            },
          ],
          related: ["website-social-publish", "posts", "products"],
        },
        {
          id: "website-contact-info",
          title: { en: "Contact info", fa: "اطلاعات تماس" },
          adminPath: "/website/contact-info",
          summary: {
            en: "Admin-defined phone/email/address/hours rows, grouped and shown on the public Contact Us page.",
            fa: "ردیف‌های تلفن/ایمیل/آدرس/ساعات کاری تعریف‌شده توسط ادمین، گروه‌بندی‌شده و نمایش‌داده‌شده در صفحه عمومی تماس با ما.",
          },
          purpose: {
            en: "Let the site manage its own contact details (grouped by office/department) without editing templates.",
            fa: "امکان مدیریت اطلاعات تماس سایت (گروه‌بندی‌شده بر اساس دفتر/بخش) بدون ویرایش قالب.",
          },
          howTo: [
            {
              en: "Pick a Type first (Phone / Email / Address / Location / Working Hours / Other) — it fills in a matching default title and icon so the row is unambiguous at a glance.",
              fa: "اول یک نوع انتخاب کنید (تلفن / ایمیل / آدرس / لوکیشن / ساعات کاری / سایر) — عنوان و آیکون پیش‌فرض متناسب را پر می‌کند تا ردیف در نگاه اول گویا باشد.",
            },
            {
              en: "Customize the title if needed (e.g. \"Sales Office Phone\"), enter the value, and optionally set a group (e.g. \"Sales Office\") to cluster related rows.",
              fa: "در صورت نیاز عنوان را شخصی‌سازی کنید (مثل «تلفن دفتر فروش»)، مقدار را وارد کنید و در صورت تمایل یک گروه (مثل «دفتر فروش») برای دسته‌بندی ردیف‌های مرتبط تنظیم کنید.",
            },
            {
              en: "Save, then check the public Contact Us page renders it under the right group — Phone/Email values render as clickable tel:/mailto: links automatically.",
              fa: "ذخیره کنید و صفحه عمومی تماس با ما را برای نمایش درست زیر گروه بررسی کنید — مقادیر تلفن/ایمیل خودکار به‌صورت لینک قابل‌کلیک tel:/mailto: نمایش داده می‌شوند.",
            },
            {
              en: "On a multi-language site, open \"Other languages\" in the dialog to translate Group/Title/Value per language — leave a field blank to fall back to the default-language value (useful for a phone number that doesn't need translating while the title/hours text does).",
              fa: "در سایت چندزبانه، بخش «سایر زبان‌ها» را در دیالوگ باز کنید تا گروه/عنوان/مقدار برای هر زبان ترجمه شود — برای برگشت به مقدار زبان پیش‌فرض، فیلد را خالی بگذارید (مفید برای شماره تلفنی که نیاز به ترجمه ندارد ولی متن عنوان/ساعات کاری دارد).",
            },
            {
              en: "Location rows take a Latitude/Longitude pair instead of a free-text value — plain coordinates, not a Google/other map URL, so the public page can build a link (or embed) for whichever map provider the site uses (OpenStreetMap today) without re-entering the data later.",
              fa: "ردیف‌های لوکیشن به‌جای مقدار متنی آزاد، یک جفت عرض/طول جغرافیایی می‌گیرند — مختصات ساده، نه لینک گوگل‌مپ یا نقشه دیگر — تا صفحه عمومی بتواند برای هر ارائه‌دهنده نقشه‌ای که سایت استفاده می‌کند (فعلاً OpenStreetMap) لینک یا نقشه بسازد، بدون نیاز به وارد کردن دوباره داده در آینده.",
            },
          ],
          related: ["website-social", "website-seo"],
        },
        {
          id: "website-api-key",
          title: { en: "Website API key", fa: "کلید API وب‌سایت" },
          adminPath: "/website/api-key",
          summary: {
            en: "Credentials the public site / integrations use to call Dotnetable APIs for this website.",
            fa: "اعتبارنامه‌هایی که سایت عمومی/یکپارچه‌سازی‌ها برای API این وب‌سایت استفاده می‌کنند.",
          },
          purpose: {
            en: "Issue and rotate API keys scoped to a website so frontends can authenticate safely.",
            fa: "صدور و چرخش کلید API محدود به وب‌سایت تا فرانت امن احراز هویت کند.",
          },
          howTo: [
            {
              en: "Open Website API Key, generate/rotate keys, store secrets outside git.",
              fa: "Website API Key را باز کنید، کلید بسازید/بچرخانید، secret را خارج از git نگه دارید.",
            },
            {
              en: "Update the consuming app configuration immediately after rotation.",
              fa: "بلافاصله بعد از چرخش، پیکربندی اپ مصرف‌کننده را به‌روز کنید.",
            },
            {
              en: "Storefront calls also send `X-Api-Version: 1.0` so a later API version does not change this site’s contract.",
              fa: "فراخوانی استورفرانت `X-Api-Version: 1.0` هم می‌فرستد تا نسخه بعدی API قرارداد این سایت را عوض نکند.",
            },
          ],
          tips: [
            {
              en: "Treat keys like passwords; revoke compromised keys at once.",
              fa: "کلید مثل رمز است؛ کلید لو رفته را فوراً باطل کنید.",
            },
          ],
          related: ["websites", "settings"],
          relatedApi: ["auth", "versioning"],
        },
        {
          id: "website-languages",
          title: { en: "Website languages", fa: "زبان‌های وب‌سایت" },
          adminPath: "/website/languages",
          summary: {
            en: "Languages enabled for a single website’s storefront and content editors.",
            fa: "زبان‌های فعال برای استورفرانت و ادیتور محتوای یک وب‌سایت.",
          },
          purpose: [
            {
              en: "Independent from the global Admin language catalog (Initial Data → Languages).",
              fa: "مستقل از کاتالوگ زبان ادمین (Initial Data → Languages).",
            },
            {
              en: "A new site typically starts with only its default language.",
              fa: "سایت جدید معمولاً فقط با زبان پیش‌فرض شروع می‌شود.",
            },
          ],
          howTo: [
            {
              en: "Enable languages needed for content; set the default carefully.",
              fa: "زبان‌های لازم محتوا را فعال کنید؛ پیش‌فرض را با دقت بگذارید.",
            },
            {
              en: "Then translate content entities (posts, products, menus) per language.",
              fa: "سپس موجودیت‌های محتوا (پست، محصول، منو) را per زبان ترجمه کنید.",
            },
          ],
          related: ["website-translations", "languages-catalog"],
        },
        {
          id: "website-translations",
          title: { en: "Website translations", fa: "ترجمه‌های وب‌سایت" },
          adminPath: "/website/translations",
          summary: {
            en: "UI/string translations for the selected website storefront.",
            fa: "ترجمه‌های رشته/UI برای استورفرانت وب‌سایت انتخاب‌شده.",
          },
          purpose: {
            en: "Override or fill localization keys used by the public site for each enabled language.",
            fa: "کلیدهای بومی‌سازی سایت عمومی را برای هر زبان فعال پر یا override کنید.",
          },
          howTo: [
            {
              en: "Open Translations for the website, filter keys, edit values per language, save.",
              fa: "Translations وب‌سایت را باز کنید، کلیدها را فیلتر کنید، per زبان ویرایش و ذخیره کنید.",
            },
          ],
          related: ["website-languages", "admin-translations"],
        },
      ],
    },

    /* ───────────────────── Content ───────────────────── */
    {
      id: "content",
      title: { en: "Content", fa: "محتوا" },
      summary: {
        en: "CMS: pages, posts, menus, slideshows, advertisements, forms, taxonomy, redirects, themes.",
        fa: "CMS: صفحه، پست، منو، اسلایدشو، تبلیغات، فرم، طبقه‌بندی، ریدایرکت، تم.",
      },
      pages: [
        {
          id: "pages",
          title: { en: "Pages", fa: "صفحات" },
          adminPath: "/content/pages",
          summary: {
            en: "Static/content pages (About, Terms, landing pages) with rich text and SEO.",
            fa: "صفحات ثابت/محتوایی (درباره ما، قوانین، لندینگ) با متن غنی و SEO.",
          },
          purpose: {
            en: "Publish long-lived pages that are not blog posts; used by menus and redirects.",
            fa: "انتشار صفحات ماندگار غیر از پست وبلاگ؛ مصرف در منو و ریدایرکت.",
          },
          howTo: [
            {
              en: "Open Pages → New. Fill title/slug, body (editor), publish state.",
              fa: "Pages → New. عنوان/اسلاگ، بدنه (ادیتور) و وضعیت انتشار را پر کنید.",
            },
            {
              en: "Open the \"SEO / Meta\" panel to set a meta title/description/keywords for this page — each is optional and falls back to the page title / site default when left blank.",
              fa: "بخش «SEO / Meta» را باز کنید تا عنوان/توضیحات/کلمات کلیدی متا برای همین صفحه تنظیم شود — هر کدام اختیاری است و در صورت خالی بودن به عنوان صفحه/پیش‌فرض سایت برمی‌گردد.",
            },
            {
              en: "Link the page from Menus when it should appear in navigation.",
              fa: "اگر باید در ناوبری باشد، از Menus به آن لینک دهید.",
            },
            {
              en: "Turn on **Homepage** for the page that should fill the public home. If none is published with that switch, the site uses a published page whose slug is `home`. **Preview on the site** opens the saved page, including a draft, for two hours.",
              fa: "**صفحهٔ اصلی** را برای صفحه‌ای روشن کنید که باید خانهٔ عمومی را پر کند. اگر هیچ صفحهٔ منتشرشده‌ای این سوئیچ را نداشته باشد، سایت از صفحهٔ منتشرشده با نامک `home` استفاده می‌کند. **پیش‌نمایش در سایت** همان صفحهٔ ذخیره‌شده را، حتی پیش‌نویس، تا دو ساعت باز می‌کند.",
            },
          ],
          related: ["menus", "redirects", "themes"],
        },
        {
          id: "posts",
          title: { en: "Posts", fa: "پست‌ها" },
          adminPath: "/content/posts",
          summary: {
            en: "Blog/articles with categories, tags, post types, and moderation-related flows.",
            fa: "مقالات/بلاگ با دسته، تگ، نوع پست و جریان‌های مرتبط با نظارت.",
          },
          purpose: {
            en: "Manage time-based or article content for the storefront/blog area.",
            fa: "مدیریت محتوای مقاله‌ای یا زمان‌دار برای بلاگ/استورفرانت.",
          },
          howTo: [
            {
              en: "Tags don't need to be created ahead of time: type a name in the Tags field on the post editor and, if no existing tag matches (case-insensitive), a \"Create tag ...\" button appears — click it to create and attach it in one step, no separate screen needed.",
              fa: "لازم نیست از قبل تگ بسازید: در فیلد Tags روی صفحه ویرایش پست یک نام تایپ کنید و اگر تگ مشابهی (بدون توجه به بزرگی/کوچکی حروف) وجود نداشت، دکمه «Create tag ...» ظاهر می‌شود — با کلیک روی آن در همان یک مرحله ساخته و به پست وصل می‌شود، بدون نیاز به صفحه جداگانه.",
            },
            {
              en: "Create a post, set taxonomy, body, media, then publish. Open \"SEO / Meta\" to override the meta title/description/keywords for this post — optional, falls back to the title/excerpt when blank.",
              fa: "پست بسازید، طبقه‌بندی، بدنه، مدیا را بگذارید و منتشر کنید. بخش «SEO / Meta» را برای تنظیم عنوان/توضیحات/کلمات کلیدی متای این پست باز کنید — اختیاری است و در صورت خالی بودن به عنوان/خلاصه برمی‌گردد.",
            },
            {
              en: "Status **Scheduled** plus **Scheduled at** publishes the post on its own when that time arrives (about once a minute). Until then it stays off the public site. A map point on the post is drawn on the public post page. **Preview on the site** opens the saved copy, including a draft, for two hours.",
              fa: "وضعیت **زمان‌بندی‌شده** به همراه **زمان زمان‌بندی** نوشته را با رسیدن آن وقت خودش منتشر می‌کند (حدود هر یک دقیقه). تا آن لحظه در سایت دیده نمی‌شود. نقطهٔ نقشه روی صفحهٔ عمومی نوشته کشیده می‌شود. **پیش‌نمایش در سایت** نسخهٔ ذخیره‌شده را، حتی پیش‌نویس، تا دو ساعت باز می‌کند.",
            },
            {
              en: "Under Photos, add more than one image. The first is the cover and stays `featuredImageUrl`. The public post page shows a slideshow when there is more than one, from the `images` array on the single-post API.",
              fa: "در بخش Photos چند عکس بگذارید. عکس اول کاور است و همان `featuredImageUrl` می‌ماند. اگر بیشتر از یکی باشد، صفحه پست آن‌ها را اسلایدشو نشان می‌دهد؛ API پست تکی آن‌ها را در آرایه `images` می‌فرستد.",
            },
            {
              en: "Save Instagram, Telegram, and X under Website → Social publishing. A website can have more than one channel on each network. The row button opens one window. Only networks that have a saved channel are shown, and you can tick all of them in one send. When a network has more than one channel, pick that network's channel. When the summary is used and the post has more than one language, pick the language. Then tick which files go to each selected network. Instagram still needs a public https address and deletes its temporary files after it accepts them. Sending again is allowed. A green mark on the row means that network has received the post before. The mark does not show a count or a time. If none of the accounts is saved, the list asks before opening Social publishing.",
              fa: "حساب اینستاگرام، تلگرام و X را در Website → Social publishing ذخیره کنید. هر وب‌سایت می‌تواند روی هر شبکه بیش از یک کانال داشته باشد. دکمه هر ردیف یک پنجره باز می‌کند. فقط شبکه‌ای که کانال ذخیره‌شده دارد دیده می‌شود و می‌توان هر سه را در یک ارسال تیک زد. اگر یک شبکه بیش از یک کانال دارد، کانال همان شبکه را انتخاب کنید. اگر خلاصه استفاده می‌شود و پست بیش از یک زبان دارد، زبان را انتخاب کنید. بعد مشخص کنید کدام فایل به کدام شبکه انتخاب‌شده برود. اینستاگرام هنوز نشانی https عمومی می‌خواهد و فایل موقت را بعد از پذیرش پاک می‌کند. ارسال دوباره مجاز است. علامت سبز روی ردیف یعنی آن شبکه قبلاً این پست را گرفته است و تعداد یا زمان را نشان نمی‌دهد. اگر هیچ حسابی ذخیره نشده باشد، فهرست قبل از رفتن به Social publishing تأیید می‌گیرد.",
            },
            {
              en: "On the post editor, open **Sample file and agent prompt**. Download the sample JSON, or copy the prompt into an AI assistant, paste your article under it (or ask it to write the article), then choose the JSON file it returns. The file fills the text fields and, when present, `location` (latitude, longitude, optional numeric kind, the main-language address, and `addresses` for other languages). Categories and the featured image stay as they are until you save.",
              fa: "در ویرایش پست، **Sample file and agent prompt** را باز کنید. فایل نمونه JSON را دانلود کنید، یا پرامپت را در یک دستیار هوش مصنوعی کپی کنید، مقاله‌تان را زیر آن بچسبانید (یا از خودش بخواهید مقاله را بنویسد) و بعد فایل JSON را انتخاب کنید. فایل، متن‌ها و در صورت وجود `location` را پر می‌کند (عرض و طول جغرافیایی، kind عددی اختیاری، آدرس زبان اصلی و `addresses` برای زبان‌های دیگر). دسته و تصویر شاخص تا زمان ذخیره همان‌طور می‌مانند.",
            },
            {
              en: "Turn on **This post has a location** to store a place type, latitude, longitude, an optional city and an address. The address can be translated per language. Place types are Unspecified (0), Office (1), Store (2), Branch (3), Showroom (4), Warehouse (5), Venue (6), Other (7), Historical and cultural (8), Recreation (9), Ecolodge (10), Backpacking (11), Restaurant (12), Pilgrimage (13), Nature (14), Camp and adventure (15) and Bazaar (16). The public site does not draw the map yet; the API already returns `hasLocation` and `location` (including numeric `kind`).",
              fa: "گزینه **This post has a location** را روشن کنید تا نوع مکان، عرض و طول جغرافیایی، شهر اختیاری و آدرس ذخیره شود. آدرس برای هر زبان قابل ترجمه است. نوع مکان یکی از این‌هاست: نامشخص (۰)، دفتر (۱)، فروشگاه (۲)، شعبه (۳)، شوروم (۴)، انبار (۵)، محل برگزاری (۶)، سایر (۷)، تاریخی و فرهنگی (۸)، تفریحی (۹)، اقامتگاه بوم‌گردی (۱۰)، کوله‌گردی (۱۱)، رستوران (۱۲)، زیارتی و مذهبی (۱۳)، طبیعت‌گردی (۱۴)، کمپ و ماجراجویی (۱۵) و بازار سنتی (۱۶). سایت عمومی هنوز نقشه را نشان نمی‌دهد؛ API از الان `hasLocation` و `location` (شامل `kind` عددی) را برمی‌گرداند.",
            },
            {
              en: "On a post type, turn on **Stable key** or **Release versions** only for help, policy, or release-note types. The post editor then shows an optional stable key and an applies-from / applies-to range. **New edition** copies the saved post, closes the previous range, and opens the next release so unchanged articles stay one row. Blog types leave both switches off and never show these fields. Add the release names under **Content versions**.",
              fa: "روی نوع پست، **Stable key** یا **Release versions** را فقط برای راهنما، سیاست یا یادداشت انتشار روشن کنید. بعد در ویرایش پست کلید ثابت و بازه applies-from / applies-to دیده می‌شود. **New edition** پست ذخیره‌شده را کپی می‌کند، بازه قبلی را می‌بندد و انتشار بعدی را باز می‌کند تا متن عوض‌نشده یک ردیف بماند. نوع بلاگ هر دو سوئیچ را خاموش می‌گذارد و این فیلدها را نشان نمی‌دهد. نام انتشارها را در **Content versions** اضافه کنید.",
            },
          ],
          related: ["content-categories", "content-tags", "post-types", "media-library", "content-comments", "content-authors"],
        },
        {
          id: "content-authors",
          title: { en: "Author bio & online résumé", fa: "بیو و رزومه آنلاین نویسنده" },
          adminPath: "/my/author-profile  ·  /content/authors",
          summary: {
            en: "Each admin member writes a short bio shown under their posts and can publish a public résumé page with skills, work, education and a timeline.",
            fa: "هر کاربر ادمین یک بیوی کوتاه برای نمایش زیر پست‌هایش می‌نویسد و می‌تواند یک صفحه رزومه عمومی با مهارت‌ها، سوابق کاری، تحصیلات و تایملاین منتشر کند.",
          },
          purpose: {
            en: "Readers see who wrote a post (the **About the author** box) and can open the author's page at `/author/{slug}` to see their story, their work and every post they wrote.",
            fa: "خواننده می‌بیند چه کسی پست را نوشته (کادر **درباره نویسنده**) و می‌تواند صفحه نویسنده را در `/author/{slug}` باز کند و داستان، کارها و همه پست‌های او را ببیند.",
          },
          howTo: [
            {
              en: "Open **My author profile** (Content menu, or your name at the top right). Fill in display name, headline and short bio. Leave **Show my bio under my posts** on to show the bio in the box under your posts.",
              fa: "**My author profile** را باز کنید (منوی محتوا، یا روی نام خود در بالا سمت راست). نام نمایشی، عنوان شغلی و بیوی کوتاه را پر کنید. گزینه **Show my bio under my posts** را روشن بگذارید تا بیو زیر پست‌هایتان نمایش داده شود.",
            },
            {
              en: "Turn on **Publish my résumé page** to make `/author/{slug}` public. Add location, public email, personal website, social links, skills (comma-separated), a long **About me**, a photo (falls back to your account avatar) and an optional downloadable CV file. Save.",
              fa: "با روشن کردن **Publish my résumé page** صفحه `/author/{slug}` عمومی می‌شود. موقعیت، ایمیل عمومی، وب‌سایت شخصی، لینک‌های شبکه اجتماعی، مهارت‌ها (با کاما جدا)، متن بلند **About me**، عکس (در صورت خالی بودن آواتار حساب استفاده می‌شود) و در صورت تمایل فایل رزومه قابل دانلود را وارد و ذخیره کنید.",
            },
            {
              en: "After the first save, use **Add item** under **Résumé & timeline** to add jobs, education, projects, certifications, awards, publications or volunteering. Items are grouped by type on the page; those with **Show on timeline** also appear on the chronological timeline (ongoing items first).",
              fa: "بعد از اولین ذخیره، با **Add item** در بخش **Résumé & timeline** سوابق کاری، تحصیلات، پروژه‌ها، گواهینامه‌ها، جوایز، انتشارات یا فعالیت داوطلبانه را اضافه کنید. آیتم‌ها در صفحه بر اساس نوع گروه‌بندی می‌شوند و آن‌هایی که **Show on timeline** دارند در تایملاین زمانی هم می‌آیند (موارد جاری اول).",
            },
            {
              en: "Multi-language sites: fill **Other languages** on the profile and in each item dialog; blank translations fall back to the default language.",
              fa: "سایت‌های چندزبانه: بخش **Other languages** را در پروفایل و در پنجره هر آیتم پر کنید؛ ترجمه خالی به زبان پیش‌فرض برمی‌گردد.",
            },
            {
              en: "Site owners with `authors.manage` see every member under Content → **Authors** and can edit anyone's profile on their website.",
              fa: "مدیر سایت با دسترسی `authors.manage` همه کاربران را در محتوا ← **Authors** می‌بیند و می‌تواند پروفایل هر کاربر سایت خود را ویرایش کند.",
            },
            {
              en: "Under **Digital visiting card**, turn on **Publish this visiting card** and set a short link such as `aliu`. The public page is `/c/aliu`. Fill name, job, phones, WhatsApp, email, website, address, logo, cover, colours, layout (flip card, photo banner or portrait), theme, up to five custom fields, two Iranian bank accounts, social links, map pins and extra languages (English, Arabic, Turkish, German, French, Russian). Visitors open **QR code** on that page to scan or share the link. **Let visitors leave their number** shows the form where a visitor saves their phone or email and why they should be called. Open **Visiting card phone book** to read, rename, note, download a contact file, or delete those rows. **Email signature** builds an HTML signature from the same card (layout, fields, font, colour) to paste into Gmail, Outlook or Apple Mail. It is not stored; change the card and open the signature page again.",
              fa: "در بخش **Digital visiting card** گزینه **Publish this visiting card** را روشن کنید و یک لینک کوتاه مثل `aliu` بگذارید. صفحه عمومی `/c/aliu` است. نام، شغل، تلفن‌ها، واتساپ، ایمیل، وب‌سایت، آدرس، لوگو، عکس کاور، رنگ‌ها، چیدمان (کارت چرخان، بنر عکس یا پرتره)، پوسته، تا پنج فیلد دلخواه، دو حساب بانکی، شبکه‌های اجتماعی، نقاط نقشه و زبان‌های اضافه (انگلیسی، عربی، ترکی، آلمانی، فرانسه، روسی) را پر کنید. بازدیدکننده روی همان صفحه دکمه **کد QR** را می‌زند تا لینک را اسکن یا هم‌رسانی کند. **Let visitors leave their number** فرم ثبت شماره یا ایمیل بازدیدکننده و دلیل تماس را نشان می‌دهد. **Visiting card phone book** همان دفتر تلفن است: دیدن، تغییر نام، یادداشت، دانلود فایل مخاطب یا حذف. **Email signature** از همان کارت یک امضای HTML می‌سازد (نمونه، فیلدها، فونت، رنگ) برای جای‌گذاری در جیمیل، اوت‌لوک یا اپل میل. امضا ذخیره نمی‌شود؛ کارت را عوض کنید و صفحه امضا را دوباره باز کنید.",
            },
          ],
          tips: [
            {
              en: "Permissions: `authors.profile` (edit my own bio & résumé) and `authors.manage` (edit everyone's on this website), in the policy editor group **Author Bio & Résumé (Posts)**. The seeded staff access levels and Administrators get `authors.profile` automatically on startup; custom access levels must be ticked by hand.",
              fa: "دسترسی‌ها: `authors.profile` (ویرایش بیو و رزومه خودم) و `authors.manage` (ویرایش همه در این سایت)، در گروه **Author Bio & Résumé (Posts)** ویرایشگر سطح دسترسی. سطوح دسترسی پیش‌فرض کارکنان و Administrators هنگام اجرا خودکار `authors.profile` را می‌گیرند؛ سطوح دسترسی سفارشی باید دستی تیک بخورند.",
            },
            {
              en: "Links must start with `http://` or `https://`; anything else is dropped on save. The About text is sanitised before it is shown.",
              fa: "لینک‌ها باید با `http://` یا `https://` شروع شوند؛ بقیه هنگام ذخیره حذف می‌شوند. متن About قبل از نمایش پاک‌سازی (sanitize) می‌شود.",
            },
            {
              en: "The slug is generated from your name when left blank and is made unique per website (`sara-ahmadi`, `sara-ahmadi-2`).",
              fa: "اگر اسلاگ خالی بماند از نام شما ساخته می‌شود و در هر سایت یکتا است (`sara-ahmadi`، `sara-ahmadi-2`).",
            },
          ],
          relatedApi: ["authors", "posts"],
          related: ["posts", "members", "policies"],
        },
        {
          id: "content-comments",
          title: { en: "Comments (posts & pages)", fa: "نظرات (پست‌ها و صفحات)" },
          adminPath: "/content/comments",
          summary: {
            en: "Moderate visitor comments on blog posts and CMS pages: approve, reject, reply, delete.",
            fa: "مدیریت نظرات بازدیدکنندگان روی پست‌ها و صفحات: تأیید، رد، پاسخ، حذف.",
          },
          purpose: {
            en: "Every comment submitted on the site is held as **Pending** and is invisible until someone approves it here. Product reviews are a separate queue (Reviews & Q&A).",
            fa: "هر نظری که در سایت ثبت شود در حالت **در انتظار** می‌ماند و تا وقتی اینجا تأیید نشود نمایش داده نمی‌شود. نظرات محصولات صف جداگانه‌ای دارند (نظرات و پرسش و پاسخ).",
          },
          howTo: [
            {
              en: "Turn comments on per post (**Comments enabled** in the post editor; the post type must allow comments too) or per page (**Comments enabled** in the page editor — off by default).",
              fa: "نظرات را برای هر پست (گزینه **Comments enabled** در ویرایش پست؛ نوع پست هم باید نظر را مجاز کرده باشد) یا هر صفحه (گزینه **Comments enabled** در ویرایش صفحه — به‌طور پیش‌فرض خاموش) روشن کنید.",
            },
            {
              en: "Open Content → Comments. The list opens on **Pending** (oldest first). Filter by status, posts/pages, or search text/name/email. **Approve all shown** approves the current page of pending comments.",
              fa: "به محتوا ← نظرات بروید. لیست روی **در انتظار** (قدیمی‌ترین اول) باز می‌شود. بر اساس وضعیت، پست/صفحه یا متن/نام/ایمیل فیلتر کنید. **Approve all shown** همه نظرات در انتظارِ صفحه فعلی را تأیید می‌کند.",
            },
            {
              en: "**Reply** publishes your answer immediately under the comment, marked as Staff; replying to a pending comment approves it too.",
              fa: "**Reply** پاسخ شما را فوراً زیر نظر با برچسب Staff منتشر می‌کند؛ پاسخ دادن به نظرِ در انتظار، آن را هم تأیید می‌کند.",
            },
            {
              en: "**Delete** removes the comment together with all replies beneath it. Deleting a post or page also deletes its comments.",
              fa: "**حذف**، نظر را همراه با تمام پاسخ‌های زیر آن پاک می‌کند. حذف پست یا صفحه هم نظرات آن را حذف می‌کند.",
            },
            {
              en: "From a post or page editor, **View comments** opens this list filtered to that item.",
              fa: "از صفحه ویرایش پست یا صفحه، **View comments** همین لیست را فقط برای همان مورد باز می‌کند.",
            },
          ],
          tips: [
            {
              en: "Permissions: `comments.view` (see the list), `comments.moderate` (approve/reject/reply), `comments.delete`. They are separate from the product-review `moderation.*` keys — grant them in the policy editor under **Comments (Posts & Pages)**.",
              fa: "دسترسی‌ها: `comments.view` (دیدن لیست)، `comments.moderate` (تأیید/رد/پاسخ)، `comments.delete`. این‌ها از کلیدهای `moderation.*` نظرات محصول جدا هستند — در ویرایش سطح دسترسی زیر گروه **Comments (Posts & Pages)** بدهید.",
            },
            {
              en: "Pending comments also show up in the dashboard's **Needs action** panel for anyone with `comments.moderate`.",
              fa: "نظرات در انتظار برای هر کسی که `comments.moderate` دارد در پنل **Needs action** داشبورد هم نمایش داده می‌شوند.",
            },
            {
              en: "The commenter's email and IP are only visible here, never on the public site.",
              fa: "ایمیل و IP نظردهنده فقط اینجا دیده می‌شود و هرگز در سایت عمومی نمایش داده نمی‌شود.",
            },
          ],
          related: ["posts", "pages", "moderation-reviews"],
        },
        {
          id: "content-categories",
          title: { en: "Content categories", fa: "دسته‌های محتوا" },
          adminPath: "/content/categories",
          summary: {
            en: "Taxonomy for posts (not product categories).",
            fa: "طبقه‌بندی پست‌ها (نه دسته‌های محصول).",
          },
          purpose: {
            en: "Group blog/content posts for navigation and filtering on the public site.",
            fa: "گروه‌بندی پست‌ها برای ناوبری و فیلتر در سایت عمومی.",
          },
          howTo: [
            {
              en: "Create categories before bulk-authoring posts; assign posts on the post editor.",
              fa: "قبل از تولید انبوه پست، دسته بسازید؛ در ادیتور پست انتساب دهید.",
            },
            {
              en: "**Summary** (up to 2000 characters, plain text) is shown above the post list of that category on the website — e.g. `/Blog/Category/news` — and is used as the page's description for search engines. Leave it blank and nothing is shown.",
              fa: "**Summary** (حداکثر ۲۰۰۰ کاراکتر، متن ساده) بالای لیست پست‌های همان دسته در سایت نمایش داده می‌شود — مثلاً `/Blog/Category/news` — و به‌عنوان توضیحات صفحه برای موتورهای جستجو هم استفاده می‌شود. اگر خالی بماند چیزی نمایش داده نمی‌شود.",
            },
            {
              en: "Multi-language sites: **Other languages** carries a name, slug and summary per language; a blank translated summary falls back to the default-language one.",
              fa: "سایت‌های چندزبانه: بخش **Other languages** برای هر زبان نام، اسلاگ و خلاصه دارد؛ خلاصه ترجمه‌نشده به زبان پیش‌فرض برمی‌گردد.",
            },
          ],
          tips: [
            {
              en: "Product categories live under Catalog → Categories (`/catalog/categories`).",
              fa: "دسته‌های محصول در Catalog → Categories (`/catalog/categories`) هستند.",
            },
            {
              en: "Line breaks in the summary are kept when it is rendered; HTML is not — it is shown as plain text.",
              fa: "خطوط جدید در خلاصه هنگام نمایش حفظ می‌شوند، اما HTML اجرا نمی‌شود و متن ساده نمایش داده می‌شود.",
            },
          ],
          related: ["posts", "content-tags", "catalog-categories"],
        },
        {
          id: "content-tags",
          title: { en: "Tags", fa: "برچسب‌ها" },
          adminPath: "/content/tags",
          summary: {
            en: "Free-form labels for posts to improve discovery.",
            fa: "برچسب‌های آزاد برای کشف‌پذیری بهتر پست‌ها.",
          },
          purpose: {
            en: "Lightweight taxonomy complementary to categories.",
            fa: "طبقه‌بندی سبک مکمل دسته‌ها.",
          },
          howTo: [
            {
              en: "This screen is for bulk cleanup (rename, merge translations, delete) — day-to-day tagging happens right on the post editor, which creates a tag on the fly if it doesn't exist yet.",
              fa: "این صفحه برای نظافت انبوه (تغییر نام، مدیریت ترجمه‌ها، حذف) است — تگ‌گذاری روزمره همان‌جا در ادیتور پست انجام می‌شود که در صورت نبودن تگ، آن را در لحظه می‌سازد.",
            },
          ],
          related: ["posts", "content-categories"],
        },
        {
          id: "post-types",
          title: { en: "Post types", fa: "انواع پست" },
          adminPath: "/content/post-types",
          summary: {
            en: "Define kinds of posts (news, tutorial, …) beyond a single blog stream.",
            fa: "تعریف گونه‌های پست (خبر، آموزش، …) فراتر از یک جریان بلاگ.",
          },
          purpose: {
            en: "Structure content models so the frontend can render different post families.",
            fa: "ساختار مدل محتوا تا فرانت خانواده‌های مختلف پست را رندر کند.",
          },
          howTo: [
            {
              en: "Create post types you need, then select them on each post.",
              fa: "نوع‌های لازم را بسازید، سپس روی هر پست انتخاب کنید.",
            },
            {
              en: "**Stable key** and **Release versions** are off by default. Turn them on only for a type that needs a permanent reference or editions per content release (1.0, 2.0). Versioning also allows a stable key.",
              fa: "**Stable key** و **Release versions** پیش‌فرض خاموش‌اند. فقط برای نوعی روشن کنید که مرجع ثابت یا نسخه به‌ازای انتشار محتوا (۱.۰، ۲.۰) می‌خواهد. نسخه‌بندی، کلید ثابت را هم مجاز می‌کند.",
            },
          ],
          related: ["posts"],
        },
        {
          id: "content-versions",
          title: { en: "Content versions", fa: "نسخه‌های محتوا" },
          adminPath: "/content/versions",
          summary: {
            en: "Optional release labels (1.0, 1.2) for versioned post types.",
            fa: "برچسب‌های اختیاری انتشار (۱.۰، ۱.۲) برای نوع پست نسخه‌دار.",
          },
          purpose: {
            en: "Give a help center or policy section a latest release and a dropdown of names. Blog posts do not use this list.",
            fa: "برای مرکز راهنما یا بخش سیاست، آخرین انتشار و فهرست نام‌ها را می‌دهد. پست بلاگ از این فهرست استفاده نمی‌کند.",
          },
          howTo: [
            {
              en: "Add a name, sort order, and mark one row Latest and Published. The public API lists only published rows. Readers who omit `version` get the latest published label.",
              fa: "یک نام و ترتیب بگذارید و یک ردیف را Latest و Published کنید. API عمومی فقط ردیف‌های منتشرشده را می‌دهد. خواننده‌ای که `version` نفرستد، آخرین برچسب منتشرشده را می‌گیرد.",
            },
          ],
          related: ["posts", "post-types"],
        },
        {
          id: "menus",
          title: { en: "Menus", fa: "منوها" },
          adminPath: "/menus",
          summary: {
            en: "Navigation trees (header/footer/…) with nested items and icons.",
            fa: "درخت ناوبری (هدر/فوتر/…) با آیتم تو در تو و آیکن.",
          },
          purpose: {
            en: "Build site navigation linking to pages, posts, custom URLs, or app routes.",
            fa: "ساخت ناوبری سایت با لینک به صفحه، پست، URL سفارشی یا مسیر اپ.",
          },
          howTo: [
            {
              en: "Create a menu, open it, add items in a tree, reorder, set icons/labels per language.",
              fa: "منو بسازید، باز کنید، آیتم درختی اضافه کنید، ترتیب و آیکن/برچسب per زبان را تنظیم کنید.",
            },
            {
              en: "Publish/enable the menu so the theme can load it by key/name.",
              fa: "منو را فعال/منتشر کنید تا تم با کلید/نام بارگذاری‌اش کند.",
            },
            {
              en: "Leave **URL** empty to use the public slug: `/page/{slug}`, `/Blog/Post/{slug}`, `/Blog/Category/{slug}`, `/Shop/Product/{slug}`, `/Shop/Category/{slug}`, `/Shop/Brand/{slug}`, `/Shop/Vendor/{slug}`. Quizzes stay `/quiz/{id}`. A filled URL is used as typed. The title can be translated; the address is shared.",
              fa: "**URL** را خالی بگذارید تا نامک عمومی ساخته شود: `/page/{slug}`، `/Blog/Post/{slug}`، `/Blog/Category/{slug}`، `/Shop/Product/{slug}`، `/Shop/Category/{slug}`، `/Shop/Brand/{slug}`، `/Shop/Vendor/{slug}`. آزمون همان `/quiz/{id}` می‌ماند. اگر URL پر باشد همان استفاده می‌شود. عنوان ترجمه می‌شود؛ آدرس برای همهٔ زبان‌ها یکی است.",
            },
          ],
          related: ["pages", "posts", "slideshows", "advertisements"],
        },
        {
          id: "slideshows",
          title: { en: "Slideshows", fa: "اسلایدشوها" },
          adminPath: "/slideshows",
          summary: {
            en: "Hero carousels and promotional slides with media and links.",
            fa: "کاروسل هیرو و اسلایدهای تبلیغاتی با مدیا و لینک.",
          },
          purpose: {
            en: "Manage marketing banners without code changes.",
            fa: "مدیریت بنرهای بازاریابی بدون تغییر کد.",
          },
          howTo: [
            {
              en: "Create a slideshow, add slides (image, title, link), order them, enable.",
              fa: "اسلایدشو بسازید، اسلاید (تصویر، عنوان، لینک) اضافه کنید، مرتب و فعال کنید.",
            },
            {
              en: "The default theme draws `header_top` under the header, `home_top` and `home_bottom` on the home page, `category_sidebar` on the blog list and the shop sidebar, and `footer_top` above the footer. `[slideshow:ID]` still embeds one slideshow inside a page or post.",
              fa: "قالب پیش‌فرض `header_top` را زیر سربرگ، `home_top` و `home_bottom` را در خانه، `category_sidebar` را در فهرست بلاگ و نوار کناری فروشگاه، و `footer_top` را بالای پاورقی می‌کشد. `[slideshow:ID]` همچنان یک اسلایدشو را داخل صفحه یا نوشته می‌گذارد.",
            },
          ],
          related: ["media-library", "menus", "advertisements"],
        },
        {
          id: "advertisements",
          title: { en: "Advertisements", fa: "تبلیغات" },
          adminPath: "/advertisements",
          summary: {
            en: "Keyword + URL text ads, per language, placed in a site location (header, footer, sidebar, home, product, blog, page).",
            fa: "تبلیغ متنی کلمه کلیدی + لینک، چندزبانه، با محل نمایش در سایت (هدر، فوتر، سایدبار، خانه، محصول، وبلاگ، صفحه).",
          },
          purpose: {
            en: "Show sponsored or promotional links on the public site without editing the theme.",
            fa: "نمایش لینک‌های تبلیغاتی در سایت عمومی بدون ویرایش تم.",
          },
          howTo: [
            {
              en: "Create an ad, set keyword and URL, pick a location, add translations for other site languages, enable.",
              fa: "تبلیغ بسازید، کلمه کلیدی و لینک را بگذارید، محل نمایش را انتخاب کنید، ترجمه زبان‌های دیگر سایت را اضافه و فعال کنید.",
            },
          ],
          related: ["menus", "slideshows", "pages"],
        },
        {
          id: "forms",
          title: { en: "Forms & surveys", fa: "فرم‌ها و نظرسنجی" },
          adminPath: "/forms",
          summary: {
            en: "Form builder, field definitions, and submission reports.",
            fa: "فرم‌ساز، تعریف فیلد و گزارش ارسال‌ها.",
          },
          purpose: {
            en: "Collect structured input from the public site (contact variants, surveys) beyond simple contact messages.",
            fa: "جمع‌آوری ورودی ساخت‌یافته از سایت عمومی (انواع تماس، نظرسنجی) فراتر از پیام تماس ساده.",
          },
          howTo: [
            {
              en: "Create a form, open the builder, add fields, configure validation, publish.",
              fa: "فرم بسازید، بیلدر را باز کنید، فیلد اضافه کنید، اعتبارسنجی را تنظیم و منتشر کنید.",
            },
            {
              en: "Use Form Report to export/review submissions.",
              fa: "از Form Report برای مرور/خروجی ارسال‌ها استفاده کنید.",
            },
          ],
          related: ["contact-messages", "email-templates"],
        },
        {
          id: "quizzes",
          title: { en: "Tests", fa: "تست‌ها" },
          adminPath: "/content/quizzes",
          summary: {
            en: "Timed tests with categories, an answer key, a score result, and an optional paid private answer.",
            fa: "آزمون زمان‌دار با دسته‌بندی، کلید جواب، نتیجه بر اساس امتیاز، و پاسخ خصوصی اختیاری بعد از پرداخت.",
          },
          purpose: {
            en: "Let a visitor take a category of tests from a menu or from the blog, see a countdown, and receive a result from their score.",
            fa: "بازدیدکننده از منو یا از وبلاگ وارد دسته تست می‌شود، زمان را می‌بیند و نتیجه را از روی امتیاز می‌گیرد.",
          },
          howTo: [
            {
              en: "Create a category (for example personality). Turn on “list on the blog” if it should appear with posts. Add a menu item of type QuizCategory with that id for a separate menu entry.",
              fa: "یک دسته بسازید (مثلاً شخصیت). اگر باید کنار پست‌ها دیده شود، نمایش در وبلاگ را روشن کنید. برای منوی جدا، آیتم منو از نوع QuizCategory با شناسه همان دسته بگذارید.",
            },
            {
              en: "Create a test in that category. Set the time limit, choose all questions or a random count, and add score bands (the general result).",
              fa: "تست را در همان دسته بسازید. زمان کل، نمایش همه سؤال‌ها یا تعداد تصادفی، و بازه‌های نتیجه کلی را مشخص کنید.",
            },
            {
              en: "Each question needs its answer key when you save it. A question can have several images (shown as slides), one or many correct options, and a written answer at the same time.",
              fa: "کلید هر سؤال همان موقع ذخیره گذاشته می‌شود. سؤال می‌تواند چند عکس (اسلاید)، یک یا چند گزینه درست، و پاسخ تشریحی را با هم داشته باشد.",
            },
            {
              en: "Turn on the private answer if you want it, and set the fee. After the test the visitor can ask for it and must leave name, phone and email. They pay online or you register the payment by hand, then you email the answer from Sittings.",
              fa: "پاسخ خصوصی را اگر لازم است روشن کنید و هزینه را بگذارید. بعد از آزمون بازدیدکننده نام، تلفن و ایمیل می‌دهد. پرداخت آنلاین یا ثبت دستی را انتخاب می‌کند و شما از صفحه نشست‌ها پاسخ را ایمیل می‌کنید.",
            },
          ],
          related: ["menus", "posts", "forms"],
        },
        {
          id: "themes",
          title: { en: "Themes", fa: "تم‌ها" },
          adminPath: "/themes",
          summary: {
            en: "Select/manage presentation themes available to websites.",
            fa: "انتخاب/مدیریت تم‌های نمایشی در دسترس وب‌سایت‌ها.",
          },
          purpose: {
            en: "Switch the visual shell of the public site among registered themes.",
            fa: "پوسته بصری سایت عمومی را بین تم‌های ثبت‌شده عوض کنید.",
          },
          howTo: [
            {
              en: "Open Themes, review available skins, activate the one for the site.",
              fa: "Themes را باز کنید، پوسته‌ها را ببینید و یکی را برای سایت فعال کنید.",
            },
          ],
          related: ["website-scripts", "pages"],
        },
        {
          id: "redirects",
          title: { en: "Redirects", fa: "ریدایرکت‌ها" },
          adminPath: "/content/redirects",
          summary: {
            en: "HTTP redirects for moved URLs (SEO-safe path changes).",
            fa: "ریدایرکت HTTP برای URLهای جابه‌جا شده (تغییر مسیر دوستانه SEO).",
          },
          purpose: {
            en: "Map old paths to new ones after renames or migrations so links and search rankings do not break.",
            fa: "مسیر قدیمی را به جدید نگاشت کنید تا لینک‌ها و رتبه جستجو نشکند.",
          },
          howTo: [
            {
              en: "Add source path → target path, choose redirect type if offered, save.",
              fa: "مسیر مبدأ → مقصد را اضافه کنید، نوع ریدایرکت را اگر هست انتخاب و ذخیره کنید.",
            },
          ],
          related: ["pages", "website-seo"],
        },
        {
          id: "moderation-reviews",
          title: { en: "Review moderation", fa: "نظارت نظرات" },
          adminPath: "/moderation/reviews",
          summary: {
            en: "Approve/reject product (or content) reviews submitted by customers.",
            fa: "تأیید/رد نظرات محصول (یا محتوا) ارسال‌شده توسط مشتریان.",
          },
          purpose: {
            en: "Quality control before reviews go public.",
            fa: "کنترل کیفیت قبل از عمومی شدن نظرات.",
          },
          howTo: [
            {
              en: "Open the reviews queue, read each item, approve or reject.",
              fa: "صف نظرات را باز کنید، هر مورد را بخوانید، تأیید یا رد کنید.",
            },
          ],
          related: ["moderation-questions", "products"],
        },
        {
          id: "moderation-questions",
          title: { en: "Q&A moderation", fa: "نظارت پرسش و پاسخ" },
          adminPath: "/moderation/questions",
          summary: {
            en: "Moderate product questions and answers from the storefront.",
            fa: "نظارت پرسش و پاسخ محصول از استورفرانت.",
          },
          purpose: {
            en: "Keep Q&A helpful and free of spam before publishing.",
            fa: "Q&A را قبل از انتشار مفید و بدون اسپم نگه دارید.",
          },
          howTo: [
            {
              en: "Work the questions queue similarly to reviews: accept, answer context, or reject.",
              fa: "صف پرسش‌ها را مانند نظرات: قبول، پاسخ‌گویی، یا رد.",
            },
          ],
          related: ["moderation-reviews", "products"],
        },
      ],
    },

    /* ───────────────────── Catalog ───────────────────── */
    {
      id: "catalog",
      title: { en: "Catalog", fa: "کاتالوگ" },
      summary: {
        en: "Products, price lists, categories, attributes, brands, warranties, vendors.",
        fa: "محصول، لیست قیمت، دسته، ویژگی، برند، گارانتی، فروشنده.",
      },
      pages: [
        {
          id: "products",
          title: { en: "Products", fa: "محصولات" },
          adminPath: "/catalog/products",
          summary: {
            en: "Core catalog: physical/digital products, variants/SKU, pricing, media, stock linkage.",
            fa: "هسته کاتالوگ: محصول فیزیکی/دیجیتال، واریانت/SKU، قیمت، مدیا، پیوند موجودی.",
          },
          purpose: [
            {
              en: "Create sellable catalog items with type (physical, download, code, service). On a platform, only website 1 adds catalog products and categories. Other sites set their own price and stock on those variants, and may add a used product with their own photos and description.",
              fa: "ایجاد اقلام قابل‌فروش با نوع (فیزیکی، دانلود، کد، سرویس). در حالت پلتفرم فقط سایت ۱ کالای کاتالوگ و دسته اضافه می‌کند. بقیه سایت‌ها روی همان واریانت‌ها قیمت و موجودی خودشان را می‌گذارند و می‌توانند کالای کارکرده را با عکس و توضیح خودشان اضافه کنند.",
            },
            {
              en: "Variants carry SKU and connect to inventory and vendor listings.",
              fa: "واریانت‌ها SKU دارند و به موجودی و لیستینگ فروشنده وصل می‌شوند.",
            },
            {
              en: "Each product has a stable **product code** `{prefix}-{ProductID}` (default `DN-42`) — not the variant SKU. Prefix is set on the website (1–3 letters). Usable in admin search, invoices, and storefront URLs `/product/DN-42`.",
              fa: "هر کالا یک **کد کالا** پایدار `{پیشوند}-{ProductID}` دارد (پیش‌فرض `DN-42`) — نه SKU واریانت. پیشوند در وب‌سایت (۱–۳ حرف) تنظیم می‌شود. در جستجوی ادمین، فاکتور و آدرس `/product/DN-42` قابل استفاده است.",
            },
            {
              en: "Pricing supports compare-at and history tools from the product editor.",
              fa: "قیمت‌گذاری compare-at و ابزار تاریخچه را از ادیتور محصول پشتیبانی می‌کند.",
            },
          ],
          howTo: [
            {
              en: "Prerequisites: categories, brands, attributes, warranties, vendors as needed.",
              fa: "پیش‌نیاز: دسته، برند، ویژگی، گارانتی، فروشنده در صورت نیاز.",
            },
            {
              en: "Products → New. Fill General (title, slug, type, descriptions), taxonomy, variants/SKU, prices, media.",
              fa: "Products → New. General (عنوان، اسلاگ، نوع، توضیح)، طبقه‌بندی، واریانت/SKU، قیمت، مدیا را پر کنید.",
            },
            {
              en: "Save. For physical goods, ensure inventory/vendor stock is set so items are sellable. Next to the customer price set purchase cost, a fixed profit, and a percent of that cost. 1,000,000 + 10,000 + 1.5% sells at 1,025,000. Leave both profit fields at zero to keep a price you typed. The same three fields are on each seller row; that row is the price the customer pays. A later receipt reprices a row that has a margin, using the typed cost, or the warehouse average when the typed cost is zero. Catalog → Price rules can then raise or lower that stored price for a category, brand, supplier, seller, or stock level.",
              fa: "ذخیره. برای کالای فیزیکی موجودی فروشنده را بگذارید تا قابل‌فروش شود. کنار قیمت مشتری بهای خرید، سود ثابت و درصد همان بها را بگذارید. ۱٬۰۰۰٬۰۰۰ + ۱۰٬۰۰۰ + ۱٫۵٪ می‌شود ۱٬۰۲۵٬۰۰۰. اگر هر دو سود صفر باشند، قیمتی که تایپ کرده‌اید می‌ماند. همین سه فیلد روی هر ردیف فروشنده است و قیمت مشتری همان ردیف است. رسید بعدی، ردیفی که حاشیه دارد را دوباره قیمت می‌کند: بهای تایپ‌شده، یا اگر صفر باشد میانگین انبار. Catalog → Price rules بعد از آن می‌تواند همان قیمت ذخیره‌شده را برای یک دسته، برند، تأمین‌کننده، فروشنده یا سطح موجودی بالا یا پایین ببرد.",
            },
            {
              en: "Use **Preview** (list eye icon, edit header, or invoice/order line link) at `/catalog/products/{id}/preview?variantId=` — storefront-like view of gallery, description, variants, attributes, warranties. Works for **unpublished / inactive** products so you can QA before publish.",
              fa: "از **پیش‌نمایش** (آیکون چشم در لیست، هدر ویرایش، یا لینک خط فاکتور/سفارش) در `/catalog/products/{id}/preview?variantId=` استفاده کنید — نمای شبیه فروشگاه: گالری، توضیح، واریانت، ویژگی، گارانتی. برای محصولات **unpublished / غیرفعال** هم کار می‌کند تا قبل از انتشار بررسی کنید.",
            },
            {
              en: "Optional: change product code prefix under Websites → edit site (default **DN**).",
              fa: "اختیاری: پیشوند کد کالا را در Websites → ویرایش سایت عوض کنید (پیش‌فرض **DN**).",
            },
            {
              en: "Instagram, Telegram, and X use the same website channels as posts, saved under Website → Social publishing. A website can have more than one channel on each network. The row button opens the same window. Only networks that have a saved channel are shown, and you can tick all of them in one send. When a network has more than one channel, pick that network's channel. When the short description is used and the product has more than one language, pick the language. Then tick which files go to each selected network. Product photos and videos fill the window. Instagram still needs a public https address and deletes its temporary files after it accepts them. Sending again is allowed. A green mark on the row means that network has received the product before. The mark does not show a count or a time. If none of the accounts is saved, the list asks before opening Social publishing.",
              fa: "اینستاگرام، تلگرام و X همان کانال‌های وب‌سایت پست‌ها هستند و در Website → Social publishing ذخیره می‌شوند. هر وب‌سایت می‌تواند روی هر شبکه بیش از یک کانال داشته باشد. دکمه هر ردیف همان پنجره را باز می‌کند. فقط شبکه‌ای که کانال ذخیره‌شده دارد دیده می‌شود و می‌توان هر سه را در یک ارسال تیک زد. اگر یک شبکه بیش از یک کانال دارد، کانال همان شبکه را انتخاب کنید. اگر توضیح کوتاه استفاده می‌شود و محصول بیش از یک زبان دارد، زبان را انتخاب کنید. بعد مشخص کنید کدام فایل به کدام شبکه انتخاب‌شده برود. عکس و ویدیوی محصول در پنجره می‌آید. اینستاگرام هنوز نشانی https عمومی می‌خواهد و فایل موقت را بعد از پذیرش پاک می‌کند. ارسال دوباره مجاز است. علامت سبز روی ردیف یعنی آن شبکه قبلاً این محصول را گرفته است و تعداد یا زمان را نشان نمی‌دهد. اگر هیچ حسابی ذخیره نشده باشد، فهرست قبل از رفتن به Social publishing تأیید می‌گیرد.",
            },
          ],
          sections: [
            {
              title: { en: "Product types", fa: "انواع محصول" },
              items: [
                {
                  en: "Physical — requires shipping and stock thinking.",
                  fa: "فیزیکی — نیاز به ارسال و فکر موجودی.",
                },
                {
                  en: "Digital download / code / service — delivery differs; stock rules may differ.",
                  fa: "دانلود دیجیتال / کد / سرویس — تحویل فرق دارد؛ قوانین موجودی ممکن است فرق کند.",
                },
              ],
            },
          ],
          tips: [
            {
              en: "Slug becomes the URL key; edit carefully after publish and use Redirects if changed.",
              fa: "اسلاگ کلید URL است؛ بعد از انتشار با احتیاط عوض کنید و در صورت نیاز Redirect بگذارید.",
            },
            {
              en: "Without store listings / on-hand stock, units may not be sellable (see Inventory).",
              fa: "بدون لیستینگ فروشگاه / موجودی on-hand ممکن است قابل‌فروش نباشد (ببینید Inventory).",
            },
          ],
          relatedApi: ["products", "inventory", "price-lists"],
          related: ["slow-sellers", "price-lists", "price-rules", "catalog-categories", "attributes", "brands", "vendors", "inventory-stock"],
          keywords: [
            { en: "sku variant price", fa: "کد کالا واریانت قیمت" },
          ],
        },
        {
          id: "slow-sellers",
          title: { en: "Slow sellers", fa: "کم‌فروش‌ها" },
          adminPath: "/catalog/slow-sellers",
          summary: {
            en: "Published products that sold few units in the last 30 days, so you can choose a discount yourself.",
            fa: "محصولات منتشرشده‌ای که در ۳۰ روز اخیر کم فروخته‌اند، تا خودتان تخفیف را انتخاب کنید.",
          },
          purpose: [
            {
              en: "One list. It does not apply a discount, coupon, or price change.",
              fa: "فقط یک لیست است. تخفیف، کوپن یا قیمت را خودش عوض نمی‌کند.",
            },
            {
              en: "A sale is units on paid, processing, shipped, or completed orders of this website. Pending, cancelled, and refunded orders are left out. The date is PaidAt, or CreatedAt when the order was never marked paid.",
              fa: "فروش یعنی تعداد روی سفارش‌های پرداخت‌شده، در حال پردازش، ارسال‌شده یا تکمیل‌شده همین سایت. سفارش در انتظار پرداخت، لغوشده و مستردشده حساب نمی‌شود. تاریخ، زمان پرداخت است و اگر نباشد زمان ثبت سفارش.",
            },
          ],
          howTo: [
            {
              en: "Catalog → Slow sellers. Set “Max units sold in 30 days” (default 2) and run. Search matches title or slug.",
              fa: "کاتالوگ ← کم‌فروش‌ها. «حداکثر تعداد فروش در ۳۰ روز» را بگذارید (پیش‌فرض ۲) و اجرا کنید. جستجو عنوان یا نامک را می‌گردد.",
            },
            {
              en: "Open **Set discount** on a row. On the product, set the compare-at price above the selling price, or create a coupon under Promotions. You choose the amount and the kind.",
              fa: "روی ردیف **ثبت تخفیف** را بزنید. در کالا قیمت قبل از تخفیف را بالاتر از قیمت فروش بگذارید، یا در پروموشن یک کوپن بسازید. مبلغ و نوع تخفیف را خودتان انتخاب می‌کنید.",
            },
          ],
          tips: [
            {
              en: "“Already set” means an active variant already has a compare-at price above its selling price. Stock on hand is shown so you can skip products you cannot ship.",
              fa: "«از قبل ثبت شده» یعنی یک واریانت فعال قیمت قبل از تخفیف بالاتر از قیمت فروش دارد. موجودی نشان داده می‌شود تا کالایی که قابل ارسال نیست را کنار بگذارید.",
            },
          ],
          related: ["products", "coupons", "inventory-stock"],
          keywords: [
            { en: "slow seller discount low sales", fa: "کم فروش تخفیف" },
          ],
        },
        {
          id: "price-lists",
          title: { en: "Price lists", fa: "لیست قیمت" },
          adminPath: "/catalog/price-lists",
          summary: {
            en: "Publish a rate table with no shop products (steel profiles, sheets, pipes). Products and USD follow are optional extras.",
            fa: "جدول نرخ بدون محصول فروشگاه (پروفیل، ورق، لوله استیل). کالا و دنبال‌کردن دلار اختیاری‌اند.",
          },
          purpose: [
            {
              en: "**No products required.** A steel mill types rows (group, spec, unit, price) and the storefront shows them as a list with last-updated date.",
              fa: "**محصول لازم نیست.** کارخانه استیل ردیف می‌نویسد (گروه، مشخصات، واحد، قیمت) و سایت همان را به‌صورت لیست با تاریخ آخرین به‌روزرسانی نشان می‌دهد.",
            },
            {
              en: "**USD is optional.** Default is the price you type in site currency. Opt into “Follow USD” only if a dollar base should move with the rate.",
              fa: "**دلار اختیاری است.** پیش‌فرض همان قیمت ارز سایت است. «دنبال‌کردن دلار» فقط اگر قیمت پایه دلاری با نرخ حرکت کند.",
            },
            {
              en: "**Shop products** is an optional second source if you already have a catalog.",
              fa: "**کالاهای فروشگاه** منبع دوم اختیاری است اگر کاتالوگ دارید.",
            },
          ],
          howTo: [
            {
              en: "Catalog → Price lists → New. Keep “Typed list — no products needed”. Title + slug → `/price-lists/{slug}` and the home page.",
              fa: "Catalog → Price lists → New. همان «لیست دستی — بدون محصول» را نگه دارید. عنوان و اسلاگ → `/price-lists/{slug}` و صفحهٔ اصلی.",
            },
            {
              en: "Open the list → Add row: e.g. group Profiles, title 40×40, unit kg, price. Repeat for sheets/pipes. Publish.",
              fa: "لیست را باز کنید → افزودن ردیف: مثلاً گروه پروفیل، عنوان ۴۰×۴۰، واحد کیلو، قیمت. برای ورق و لوله تکرار کنید. منتشر کنید.",
            },
            {
              en: "Optional: Follow USD, or switch the list to shop products later.",
              fa: "اختیاری: دنبال‌کردن دلار، یا بعداً منبع را به کالاهای فروشگاه عوض کنید.",
            },
          ],
          tips: [
            {
              en: "Enabled by default for commerce website types (catalog, store, auction, real estate, restaurant, crowdfunding).",
              fa: "برای تایپ‌های فروشگاهی (کاتالوگ، فروشگاه، حراج، املاک، رستوران، crowdfunding) به‌صورت پیش‌فرض فعال است.",
            },
            {
              en: "Public API: `GET /api/PriceLists` and `GET /api/PriceLists/{slug}` (website key).",
              fa: "API عمومی: `GET /api/PriceLists` و `GET /api/PriceLists/{slug}` (کلید وب‌سایت).",
            },
          ],
          relatedApi: ["price-lists"],
          related: ["products", "currency-rates"],
          keywords: [
            { en: "price list steel rates no products", fa: "لیست قیمت استیل بدون محصول" },
          ],
        },
        {
          id: "price-rules",
          title: { en: "Price rules", fa: "قوانین قیمت" },
          adminPath: "/catalog/price-rules",
          summary: {
            en: "Batch markup, underlay, or discount on stored sell prices. Search and the product page keep reading that stored price.",
            fa: "روکش، زیرکش یا تخفیف دسته‌ای روی قیمت فروش ذخیره‌شده. جستجو و صفحه محصول همان قیمت ذخیره‌شده را می‌خوانند.",
          },
          purpose: [
            {
              en: "A rule adds a fixed amount and a percent. Markup raises the price. Underlay lowers it. Discount lowers it and sets compare-at to the price from before the rule, so the old price can show struck through.",
              fa: "هر قانون یک مبلغ ثابت و یک درصد می‌گذارد. روکش قیمت را بالا می‌برد. زیرکش آن را پایین می‌آورد. تخفیف آن را پایین می‌آورد و قیمت قبلی را به‌عنوان قیمت قبل از تخفیف نگه می‌دارد.",
            },
            {
              en: "Filters are category (including its subcategories), brand, supplier (a variant that has a stock movement from that supplier), seller, one product id, and stock under a number. Leave them empty to cover every product on the website. A listing with a filled price override is left alone.",
              fa: "فیلترها: دسته (با زیردسته‌ها)، برند، تأمین‌کننده (واریانتی که گردش انبار از آن تأمین‌کننده دارد)، فروشنده، شناسه یک محصول، و موجودی کمتر از یک عدد. اگر خالی بمانند همه محصولات همان وب‌سایت را می‌گیرند. ردیف فروشنده‌ای که قیمت جایگزین پر داشته باشد دست نمی‌خورد.",
            },
            {
              en: "Higher priority runs first. If “Apply with other rules” is off, lower rules are skipped. If it is on, the next rule runs on the price this one just produced. Dates are inclusive Iran calendar days, for example 1 Esfand through the end of Farvardin.",
              fa: "عدد اولویت بالاتر اول اجرا می‌شود. اگر «اعمال همراه قوانین دیگر» خاموش باشد، قانون‌های پایین‌تر رد می‌شوند. اگر روشن باشد، قانون بعدی روی قیمتی که این یکی ساخته اجرا می‌شود. تاریخ‌ها روز تقویم ایران‌اند و خود ابتدا و انتها را شامل می‌شوند، مثلاً ۱ اسفند تا پایان فروردین.",
            },
          ],
          howTo: [
            {
              en: "Catalog → Price rules → New. Pick markup, enter 10,000 and 1.5, and a category or other filter. Save writes the prices immediately. 1,000,000 becomes 1,025,000.",
              fa: "Catalog → Price rules → New. روکش را انتخاب کنید، ۱۰٬۰۰۰ و ۱٫۵ و یک دسته یا فیلتر دیگر بگذارید. ذخیره همان لحظه قیمت‌ها را می‌نویسد. ۱٬۰۰۰٬۰۰۰ می‌شود ۱٬۰۲۵٬۰۰۰.",
            },
            {
              en: "Set From and Through for a season, then a second rule with later dates and a different amount. When the first day is outside the window, the stored price goes back to the price before the rule (the margin or the price you typed) and the next open rule is applied.",
              fa: "از و تا را برای یک فصل بگذارید، بعد قانون دوم با تاریخ‌های بعدی و مبلغ دیگر. وقتی امروز بیرون از بازه باشد، قیمت ذخیره‌شده به قیمت قبل از قانون (حاشیه سود یا قیمتی که تایپ کرده‌اید) برمی‌گردد و قانون باز بعدی اعمال می‌شود.",
            },
            {
              en: "“Only when stock is under 50” waits until sellable stock is below 50. Unlimited digital stock does not match. That check runs about once a minute, and only on rows under the threshold or already using a stock rule. Saving a rule or a product price applies at once.",
              fa: "«فقط وقتی موجودی کمتر از ۵۰ است» تا وقتی موجودی قابل‌فروش زیر ۵۰ نرفته صبر می‌کند. موجودی نامحدود دیجیتال شامل نمی‌شود. این بررسی حدود هر یک دقیقه یک‌بار است و فقط ردیف‌های زیر آستانه یا ردیف‌هایی که قبلاً با قانون موجودی قیمت خورده‌اند. ذخیره قانون یا قیمت محصول همان لحظه اعمال می‌شود.",
            },
          ],
          tips: [
            {
              en: "The per-variant margin (cost + fixed + percent of cost) is still the base. Rules sit on top of that stored price. Coupons stay a separate checkout discount. Published price lists are still a rate sheet, not the cart.",
              fa: "حاشیه سود هر واریانت (بها + مبلغ ثابت + درصد بها) هنوز قیمت پایه است. قانون‌ها روی همان قیمت ذخیره‌شده می‌نشینند. کوپن تخفیف جداگانه تسویه‌حساب است. لیست قیمت منتشرشده هنوز برگه نرخ است، نه سبد خرید.",
            },
          ],
          related: ["products", "price-lists", "coupons", "inventory-stock"],
          keywords: [
            { en: "price rule markup discount category supplier season stock", fa: "قانون قیمت روکش تخفیف دسته تامین کننده فصل موجودی" },
          ],
        },
        {
          id: "catalog-categories",
          title: { en: "Product categories", fa: "دسته‌های محصول" },
          adminPath: "/catalog/categories",
          summary: {
            en: "Hierarchical product taxonomy and attribute assignment per category. The picker opens one level at a time so a taxonomy of several thousand categories stays usable.",
            fa: "طبقه‌بندی سلسله‌مراتبی محصول و انتساب ویژگی به هر دسته. انتخاب‌گر هر بار یک سطح را باز می‌کند تا چند هزار دسته قابل استفاده بماند.",
          },
          purpose: {
            en: "Organize the shop catalog and control which attributes appear for products in a category. On a platform, only website 1 adds categories. Other sites send a catalog request. Each website, including website 1, can limit which of those categories its own shop shows at /catalog/categories/visibility.",
            fa: "سازمان‌دهی کاتالوگ فروشگاه و کنترل اینکه کدام ویژگی‌ها برای محصولات یک دسته ظاهر شوند. در حالت پلتفرم فقط سایت ۱ دسته اضافه می‌کند. بقیه سایت‌ها درخواست کاتالوگ می‌فرستند. هر وب‌سایت، از جمله سایت ۱، در /catalog/categories/visibility تعیین می‌کند کدام دسته‌ها در ویترین خودش دیده شوند.",
          },
          howTo: [
            {
              en: "Open one level, or search by name. Attach attribute definitions used at product edit time. Deactivate a category to hide it and its children. Detach removes it from its parent and leaves it as a root. Delete branch removes an unused subtree.",
              fa: "یک سطح را باز کنید یا با نام جستجو کنید. ویژگی‌های لازم برای ویرایش محصول را وصل کنید. غیرفعال کردن، دسته و فرزندانش را پنهان می‌کند. جدا کردن از والد، آن را ریشه می‌کند. حذف شاخه، زیردرخت بدون کالا را برمی‌دارد.",
            },
          ],
          tips: [
            {
              en: "Different from Content → Categories (`/content/categories`). Google import, diff, and translation live at `/catalog/categories/taxonomy`.",
              fa: "متفاوت از Content → Categories (`/content/categories`). ورود گوگل، مقایسه و ترجمه در `/catalog/categories/taxonomy` است.",
            },
          ],
          related: ["products", "attributes", "catalog-taxonomy", "catalog-requests", "catalog-visibility"],
        },
        {
          id: "catalog-visibility",
          title: { en: "Visible categories", fa: "دسته‌های قابل نمایش" },
          adminPath: "/catalog/categories/visibility",
          summary: {
            en: "Each website chooses which product categories its shop shows. A toy store can show Toys and a few branches, not the whole taxonomy.",
            fa: "هر وب‌سایت انتخاب می‌کند ویترینش کدام دسته‌های محصول را نشان دهد. فروشگاه اسباب‌بازی می‌تواند فقط اسباب‌بازی و چند شاخه را نشان دهد، نه کل طبقه‌بندی را.",
          },
          purpose: {
            en: "Website 1 and every subsidiary keep their own allow-list. Checking a category does not check the categories under it. Use Show branch when the whole branch should be included. Parents of a checked category stay in the menu; their own products stay hidden unless the parent is checked.",
            fa: "سایت ۱ و هر سایت زیرمجموعه فهرست مجاز خودش را دارد. تیک یک دسته، دسته‌های زیرش را تیک نمی‌زند. برای کل یک شاخه از «نمایش شاخه» استفاده کنید. والد یک دسته انتخاب‌شده در منو می‌ماند؛ کالاهای خود والد پنهان می‌مانند مگر خود والد هم انتخاب شده باشد.",
          },
          howTo: [
            {
              en: "Open Visible categories, pick the website, turn on “Only show selected categories”, check the categories (or a whole branch), and save. Turning the switch off shows the whole catalog again.",
              fa: "دسته‌های قابل نمایش را باز کنید، وب‌سایت را انتخاب کنید، «فقط دسته‌های انتخاب‌شده» را روشن کنید، دسته‌ها یا یک شاخه کامل را علامت بزنید و ذخیره کنید. خاموش کردن سوییچ دوباره کل کاتالوگ را نشان می‌دهد.",
            },
          ],
          related: ["catalog-categories", "products"],
        },
        {
          id: "catalog-taxonomy",
          title: { en: "Google product taxonomy", fa: "طبقه‌بندی محصول گوگل" },
          adminPath: "/catalog/categories/taxonomy",
          summary: {
            en: "Website 1 stores every Google product-category id, imports the missing ones, and round-trips names through an xlsx file for translation.",
            fa: "سایت ۱ همه شناسه‌های دسته محصول گوگل را نگه می‌دارد، موارد واردنشده را می‌سازد، و نام‌ها را با فایل xlsx برای ترجمه رفت و برگشت می‌دهد.",
          },
          purpose: {
            en: "Keep a diff of Google's taxonomy file and translate category names without renaming the workbook columns.",
            fa: "مقایسه فایل طبقه‌بندی گوگل و ترجمه نام دسته‌ها بدون تغییر نام ستون‌های اکسل.",
          },
          howTo: [
            {
              en: "Sync the Google file, import the new ids you want, export xlsx, fill TranslatedName, and import the same columns back. A blank TranslatedName is skipped.",
              fa: "فایل گوگل را همگام کنید، شناسه‌های تازه را وارد کنید، xlsx بگیرید، TranslatedName را پر کنید و همان ستون‌ها را برگردانید. TranslatedName خالی رد می‌شود.",
            },
          ],
          related: ["catalog-categories"],
        },
        {
          id: "catalog-requests",
          title: { en: "Catalog requests", fa: "درخواست‌های کاتالوگ" },
          adminPath: "/catalog/requests",
          summary: {
            en: "On a platform, sites other than website 1 ask for a product, or a new category plus a product. Saving the request emails website 1.",
            fa: "در حالت پلتفرم، سایت‌های غیر از سایت ۱ برای یک کالا، یا یک دسته تازه به‌همراه کالا، درخواست می‌فرستند. با ذخیره درخواست به سایت ۱ ایمیل می‌رود.",
          },
          purpose: {
            en: "Keep one shared catalog. Approval records the decision. Website 1 still creates the product with its brand, variant, and price.",
            fa: "یک کاتالوگ مشترک بماند. تأیید فقط تصمیم را ثبت می‌کند. سایت ۱ هنوز کالا را با برند، واریانت و قیمت می‌سازد.",
          },
          howTo: [
            {
              en: "Choose an existing category or propose a new one, enter the product title, and send. Website 1 reviews the queue.",
              fa: "یک دسته موجود را انتخاب کنید یا دسته تازه پیشنهاد دهید، عنوان کالا را بنویسید و بفرستید. سایت ۱ صف را بررسی می‌کند.",
            },
          ],
          related: ["catalog-categories", "products"],
        },
        {
          id: "attributes",
          title: { en: "Attributes", fa: "ویژگی‌ها" },
          adminPath: "/catalog/attributes",
          summary: {
            en: "Attribute definitions (color, size, material, …) reused across categories/products.",
            fa: "تعریف ویژگی‌ها (رنگ، سایز، جنس، …) قابل‌استفاده در دسته/محصول.",
          },
          purpose: {
            en: "Standardize product specs and variant option axes.",
            fa: "استانداردسازی مشخصات محصول و محورهای گزینه واریانت.",
          },
          howTo: [
            {
              en: "Define attributes first, map them onto categories, then fill values on products/variants.",
              fa: "اول ویژگی تعریف کنید، به دسته نگاشت کنید، بعد روی محصول/واریانت مقدار بدهید.",
            },
          ],
          related: ["catalog-categories", "products"],
        },
        {
          id: "brands",
          title: { en: "Brands", fa: "برندها" },
          adminPath: "/catalog/brands",
          summary: {
            en: "Brand master data attached to products for filtering and merchandising.",
            fa: "داده اصلی برند متصل به محصول برای فیلتر و فروش.",
          },
          purpose: {
            en: "Maintain brand names/logos used in the catalog.",
            fa: "نگهداری نام/لوگوی برندهای کاتالوگ.",
          },
          howTo: [
            {
              en: "Create brands, then select them on product edit.",
              fa: "برند بسازید، سپس در ویرایش محصول انتخاب کنید.",
            },
          ],
          related: ["products"],
        },
        {
          id: "warranties",
          title: { en: "Warranties", fa: "گارانتی‌ها" },
          adminPath: "/catalog/warranties",
          summary: {
            en: "Warranty plans you can attach to products.",
            fa: "طرح‌های گارانتی قابل اتصال به محصول.",
          },
          purpose: {
            en: "Describe guarantee duration/terms shown with catalog items.",
            fa: "مدت/شرایط ضمانت نمایش‌داده‌شده کنار اقلام کاتالوگ.",
          },
          howTo: [
            {
              en: "Define warranty records, assign on products as needed.",
              fa: "رکورد گارانتی تعریف کنید و در صورت نیاز به محصول وصل کنید.",
            },
          ],
          related: ["products"],
        },
        {
          id: "marketplace",
          title: { en: "Search Engines", fa: "موتورهای جستجوی محصول" },
          adminPath: "/catalog/marketplace",
          summary: {
            en: "Product feeds and marketplace pushes: Torob, Emalls, Google Shopping, Digikala, Basalam.",
            fa: "فید محصولات و ارسال به مارکت‌پلیس‌ها: ترب، اِمالز، گوگل شاپینگ، دیجی‌کالا، باسلام.",
          },
          purpose: {
            en: "Register one channel per engine. Feed channels publish a crawlable URL the engine reads on its own schedule; API channels push the catalog to an engine that issues seller credentials.",
            fa: "برای هر موتور یک کانال ثبت کنید. کانال‌های فیدی یک آدرس عمومی منتشر می‌کنند که موتور خودش دوره‌ای می‌خواند؛ کانال‌های API کاتالوگ را به موتوری می‌فرستند که به فروشنده کلید داده است.",
          },
          howTo: [
            {
              en: "Add Channel → pick the engine. Google Merchant Center needs no credentials; its RSS 2.0 feed is built from the spec.",
              fa: "افزودن کانال → انتخاب موتور. گوگل مرچنت سنتر نیاز به کلید ندارد؛ فید RSS 2.0 آن طبق مشخصات رسمی ساخته می‌شود.",
            },
            {
              en: "For Torob/Emalls pick “Custom product feed” and type the tag names from the schema that engine gave your shop — the field mapping accepts placeholders like {title}, {price}, {availability}, so no code change is needed.",
              fa: "برای ترب/اِمالز گزینه «فید سفارشی» را انتخاب کنید و نام تگ‌ها را طبق مستنداتی که آن موتور به فروشگاه شما داده وارد کنید — نگاشت فیلد جای‌نگهدارهایی مثل {title}، {price} و {availability} را می‌پذیرد و نیازی به تغییر کد نیست.",
            },
            {
              en: "Copy the Feed URL from the channel card into the engine's seller panel. The URL carries an unguessable token, so the catalog is not readable by website id.",
              fa: "آدرس فید را از کارت کانال در پنل فروشندگان آن موتور ثبت کنید. این آدرس یک توکن غیرقابل‌حدس دارد، بنابراین کاتالوگ با شناسه سایت قابل خواندن نیست.",
            },
            {
              en: "For Digikala Seller Center or Basalam pick “Marketplace API” and paste the endpoint, token and body template from their seller documentation, then set an auto-sync interval.",
              fa: "برای دیجی‌کالا سلر سنتر یا باسلام گزینه «API مارکت‌پلیس» را انتخاب کنید و اندپوینت، توکن و قالب بدنه را از مستندات فروشندگی آن‌ها وارد کنید، سپس بازه همگام‌سازی خودکار را تنظیم کنید.",
            },
            {
              en: "Categories opens the per-channel rules: tick which categories are offered (when the channel is not set to send everything) and map each one to the engine's own category id/path.",
              fa: "دکمه «دسته‌بندی‌ها» قواعد اختصاصی همان کانال را باز می‌کند: انتخاب دسته‌های قابل ارسال (وقتی کانال روی ارسال همه‌چیز نیست) و نگاشت هر دسته به شناسه/مسیر دسته در آن موتور.",
            },
            {
              en: "Sync Now runs the channel immediately and writes a log row; the history icon shows the last runs with item counts and any rejection message.",
              fa: "«همگام‌سازی فوری» کانال را بی‌درنگ اجرا و یک ردیف لاگ ثبت می‌کند؛ آیکن تاریخچه اجراهای اخیر را با تعداد اقلام و پیام خطای احتمالی نشان می‌دهد.",
            },
          ],
          tips: [
            {
              en: "Price divisor exists because most Iranian engines bill in Toman while the shop prices in Rial — set it to 10 there, or the engine shows a ten-times price.",
              fa: "«تقسیم‌کننده قیمت» برای این است که بیشتر موتورهای ایرانی قیمت را به تومان می‌خواهند در حالی که فروشگاه به ریال قیمت‌گذاری می‌کند — آن را روی ۱۰ بگذارید وگرنه قیمت ده‌برابر نمایش داده می‌شود.",
            },
            {
              en: "Only active, non catalog-only products with an active variant are offered, and stock comes from inventory on hand minus reservations.",
              fa: "فقط محصولات فعال و غیر «صرفاً کاتالوگ» که واریانت فعال دارند ارسال می‌شوند و موجودی از «موجودی انبار منهای رزروشده» محاسبه می‌شود.",
            },
          ],
          related: ["products", "catalog-categories", "inventory"],
        },
        {
          id: "vendors",
          title: { en: "Vendors", fa: "فروشندگان" },
          adminPath: "/catalog/vendors",
          summary: {
            en: "Sellers on a marketplace-style site: display vendors, member-managed vendors, or linked websites with virtual credit.",
            fa: "فروشندگان در سایت مارکت‌پلیس: نمایشی، مدیریت‌شده توسط عضو، یا وب‌سایت لینک‌شده با اعتبار مجازی.",
          },
          purpose: [
            {
              en: "Represent who sells a listing — essential for multi-vendor and inter-site commerce.",
              fa: "مشخص می‌کند چه کسی لیستینگ را می‌فروشد — ضروری برای چندفروشنده و تجارت بین‌سایتی.",
            },
            {
              en: "Vendor products (listings) carry price/stock that feed sellable inventory.",
              fa: "محصولات فروشنده (لیستینگ) قیمت/موجودی دارند که موجودی قابل‌فروش را تغذیه می‌کند.",
            },
            {
              en: "Virtual credit and settlements relate to vendor economics.",
              fa: "اعتبار مجازی و تسویه‌ها به اقتصاد فروشنده مربوط است.",
            },
          ],
          howTo: [
            {
              en: "Create a vendor with the correct type, then open Vendor Products to attach catalog products.",
              fa: "فروشنده با نوع درست بسازید، سپس Vendor Products را برای اتصال محصولات کاتالوگ باز کنید.",
            },
            {
              en: "Maintain listing price and stock; inventory on-hand syncs from store listings where applicable.",
              fa: "قیمت و استوک لیستینگ را نگه دارید؛ on-hand موجودی در صورت کاربرد از لیستینگ‌ها sync می‌شود.",
            },
            {
              en: "Set **Settle in** (KRW, USD, IRR, …). Linked sites: catalog can stay USD; payout converts sale currency → USD → settle currency. Empty = same as the order. If the conversion rate is missing, save is blocked and you are sent to **Exchange Rates** to add units per 1 USD.",
              fa: "**ارز تسویه** را بگذارید (کرون، دلار، ریال، …). سایت لینک‌شده: کاتالوگ دلار بماند؛ پرداخت ریال → دلار → ارز تسویه. خالی = همان ارز سفارش. اگر نرخ تبدیل نباشد ذخیره قفل است و باید در **نرخ ارز** واحد به‌ازای ۱ دلار را ثبت کنید.",
            },
            {
              en: "Use vendor credit screens when the business model uses internal credit (separate from formal Settlements).",
              fa: "اگر مدل کسب‌وکار اعتبار داخلی دارد از صفحات اعتبار فروشنده استفاده کنید (جدا از Settlements رسمی).",
            },
          ],
          tips: [
            {
              en: "Marketplace seller accounts may see a reduced admin surface (their products/orders).",
              fa: "حساب فروشنده مارکت‌پلیس ممکن است سطح ادمین محدود (محصول/سفارش خودش) ببیند.",
            },
          ],
          related: ["products", "inventory-stock", "settlements", "vendor-products", "vendor-credit"],
        },
        {
          id: "vendor-products",
          title: { en: "Vendor products (listings)", fa: "محصولات فروشنده (لیستینگ)" },
          adminPath: "/catalog/vendors/{id}/products",
          summary: {
            en: "Per-vendor sellable listings: which products a vendor offers, at what price/stock.",
            fa: "لیستینگ قابل‌فروش per فروشنده: چه محصولی، با چه قیمت/موجودی.",
          },
          purpose: {
            en: "Bridge between catalog products and a concrete seller’s offer — this is what customers actually buy in multi-vendor setups.",
            fa: "پل بین محصول کاتالوگ و پیشنهاد فروشنده — در چندفروشنده همان چیزی است که مشتری می‌خرد.",
          },
          howTo: [
            {
              en: "From Vendors, open a vendor’s products page.",
              fa: "از Vendors صفحه محصولات یک فروشنده را باز کنید.",
            },
            {
              en: "Add product/variant listings, set commercial fields and stock.",
              fa: "لیستینگ محصول/واریانت اضافه کنید، فیلدهای تجاری و موجودی را بگذارید.",
            },
          ],
          related: ["vendors", "products", "inventory-stock"],
        },
        {
          id: "vendor-credit",
          title: { en: "Vendor credit", fa: "اعتبار فروشنده" },
          adminPath: "/catalog/vendors/{id}/credit",
          summary: {
            en: "Virtual credit between host and linked site/vendor (catalog visibility while credit remains). Not the same as Finance → Settlements.",
            fa: "اعتبار مجازی بین میزبان و سایت/فروشنده لینک‌شده (نمایش کاتالوگ تا وقتی اعتبار هست). با Finance → Settlements یکی نیست.",
          },
          howTo: [
            {
              en: "Open Vendors → credit for a vendor. Grant/adjust amount, review history.",
              fa: "Vendors → credit یک فروشنده. مبلغ grant/adjust و تاریخچه را ببینید.",
            },
            {
              en: "Attach credit agreements / settlement scans with **Upload scan** on the same page.",
              fa: "قرارداد اعتبار / اسکن تسویه را با **Upload scan** روی همان صفحه پیوست کنید.",
            },
          ],
          related: ["vendors", "settlements", "products"],
        },
      ],
    },

    /* ───────────────────── Inventory ───────────────────── */
    {
      id: "inventory",
      title: { en: "Inventory", fa: "موجودی انبار" },
      summary: {
        en: "Track how many units you can sell, what is reserved for open orders, and who supplies you. The admin drawer lists **Orders** and **Customer returns** first under Inventory.",
        fa: "ببینید چند عدد کالا برای فروش دارید، چندتایش برای سفارش‌های باز قفل شده، و از چه کسانی تأمین می‌کنید. در منوی ادمین **سفارش‌ها** و **برگشت مشتری** اول زیر Inventory می‌آیند.",
      },
      pages: [
        {
          id: "inventory-stock",
          title: { en: "Stock", fa: "موجودی (Stock)" },
          adminPath: "/inventory",
          summary: {
            en: "This is your stock board: for every product code (SKU) you see how many you have, how many are locked for unpaid orders, and how many you can still sell.",
            fa: "این صفحه تابلوی موجودی شماست: برای هر کد کالا (SKU) می‌بینید چند تا دارید، چند تا برای سفارش‌های پرداخت‌نشده قفل شده، و چند تا هنوز می‌توانید بفروشید.",
          },
          access: {
            en: "Need InventoryView to open; InventoryEdit to press Adjust",
            fa: "برای دیدن: InventoryView — برای دکمه Adjust: InventoryEdit",
          },
          purpose: [
            {
              en: "**Why this page exists:** products alone do not tell you “can a customer buy 3 more?” Stock answers that with real numbers.",
              fa: "**این صفحه برای چیست؟** فقط ساختن محصول کافی نیست؛ مشتری می‌پرسد «۳ تا دیگه موجوده؟». جواب این سؤال همین‌جاست.",
            },
            {
              en: "**What you do here day to day:** watch quantities, spot Low stock, and fix wrong counts with **Adjust** (receive goods, break/damage write-off, count correction).",
              fa: "**کار روزمره شما اینجا:** نگاه به تعدادها، دیدن هشدار کمبود (Low)، و درست‌کردن عدد اشتباه با **Adjust** (ورود کالا، ضایعات، اصلاح شمارش).",
            },
            {
              en: "**What you do *not* do here:** you do not create products (that is Catalog → Products), and you do not manage suppliers’ company data (that is Suppliers).",
              fa: "**اینجا چه کاری *نمی‌کنید*:** محصول جدید نمی‌سازید (آن کار Catalog → Products است) و مشخصات شرکت تأمین‌کننده را اینجا وارد نمی‌کنید (آن کار Suppliers است).",
            },
          ],
          columns: [
            {
              term: { en: "Product", fa: "محصول" },
              def: {
                en: "Display name of the product (for example “Blue T-Shirt”).",
                fa: "نام نمایشی کالا (مثلاً «تی‌شرت آبی»).",
              },
            },
            {
              term: { en: "SKU", fa: "SKU" },
              def: {
                en: "The unique code of that size/color variant. Stock is always per SKU, not only per product title.",
                fa: "کد یکتای همان مدل/سایز/رنگ. موجودی همیشه روی SKU است، نه فقط روی اسم محصول.",
              },
            },
            {
              term: { en: "On Hand", fa: "موجود (On Hand)" },
              def: {
                en: "How many physical (or digital-tracked) units you currently count as in stock for this website.\nIn Dotnetable this total comes from **store listings** (vendor product stock). If nothing is listed for sale, it is not sellable even if a product card exists.",
                fa: "چند واحد الان به‌عنوان موجودی این سایت شمرده می‌شود.\nدر Dotnetable این عدد از **لیستینگ فروش** (موجودی محصول فروشنده) جمع می‌شود. اگر چیزی برای فروش لیست نشده باشد، حتی با وجود کارت محصول، قابل‌فروش نیست.",
              },
            },
            {
              term: { en: "Reserved", fa: "رزرو (Reserved)" },
              def: {
                en: "Units **already promised** to open orders that are not finished yet (typically waiting for payment).\nThey still sit in the warehouse, but another customer must not take them.",
                fa: "تعدادی که **از قبل به سفارش‌های باز وعده داده شده** (معمولاً منتظر پرداخت).\nهنوز در انبار هستند، ولی مشتری دیگری نباید همان‌ها را بخرد.",
              },
            },
            {
              term: { en: "Available", fa: "قابل فروش (Available)" },
              def: {
                en: "**Available = On Hand − Reserved**\nThis is the number new carts/orders can still take right now.",
                fa: "**قابل‌فروش = موجود − رزرو**\nهمین عددی است که سبد/سفارش جدید الان می‌تواند بردارد.",
              },
            },
            {
              term: { en: "Status", fa: "وضعیت" },
              def: {
                en: "**OK** = enough stock relative to reorder level. **Low** = On Hand is at or below the reorder warning level — time to restock.",
                fa: "**OK** یعنی نسبت به سطح هشدار وضعیت خوب است. **Low** یعنی موجودی به سطح سفارش‌مجدد رسیده یا پایین‌تر — وقت تأمین دوباره است.",
              },
            },
            {
              term: { en: "Adjust", fa: "Adjust" },
              def: {
                en: "Button to change stock by a plus or minus amount (not by typing a random absolute number in the grid).",
                fa: "دکمه تغییر موجودی با عدد مثبت یا منفی (نه با تایپ مستقیم یک عدد مطلق وسط جدول).",
              },
            },
          ],
          example: {
            intro: [
              {
                en: "Imagine SKU `TSHIRT-BLU-L` (Blue T-Shirt, size L).",
                fa: "فرض کنید SKU `TSHIRT-BLU-L` (تی‌شرت آبی سایز L).",
              },
            ],
            steps: [
              {
                en: "You received 20 pieces from the supplier → after Adjust **+20**, **On Hand = 20**, Reserved = 0, **Available = 20**.",
                fa: "از تأمین‌کننده ۲۰ عدد آمد → با Adjust **+20** می‌شود: **موجود = ۲۰**، رزرو = ۰، **قابل‌فروش = ۲۰**.",
              },
              {
                en: "A customer places an order for 3 but has not paid yet → system **reserves** 3. Now On Hand = 20, **Reserved = 3**, **Available = 17**.",
                fa: "مشتری ۳ عدد سفارش می‌دهد ولی هنوز پرداخت نکرده → سیستم **۳ تا رزرو** می‌کند. حالا موجود = ۲۰، **رزرو = ۳**، **قابل‌فروش = ۱۷**.",
              },
              {
                en: "Customer pays and the order is fulfilled → stock leaves as a **Sale**. On Hand becomes 17, Reserved back to 0, Available = 17.",
                fa: "مشتری پرداخت می‌کند و سفارش نهایی/تحویل می‌شود → موجودی با حرکت **Sale** کم می‌شود. موجود = ۱۷، رزرو دوباره ۰، قابل‌فروش = ۱۷.",
              },
              {
                en: "If instead the customer never pays and the order is cancelled → reservation is **released**. Numbers return to On Hand 20 / Reserved 0 / Available 20 (nothing left the shelf).",
                fa: "اگر مشتری پرداخت نکند و سفارش لغو شود → رزرو **آزاد** می‌شود. اعداد برمی‌گردند به موجود ۲۰ / رزرو ۰ / قابل‌فروش ۲۰ (چیزی از قفسه کم نشده).",
              },
              {
                en: "You find 1 damaged unit in the warehouse → Adjust **−1** with note “damaged”. On Hand 19.",
                fa: "۱ عدد در انبار خراب است → Adjust **−1** با یادداشت «ضایعات». موجود ۱۹.",
              },
            ],
            result: {
              en: "Rule of thumb: **On Hand** = what is on the shelf; **Reserved** = promised to open orders; **Available** = what a new customer can still buy.",
              fa: "قانون سرانگشتی: **موجود** = روی قفسه؛ **رزرو** = وعده به سفارش‌های باز؛ **قابل‌فروش** = چیزی که مشتری جدید هنوز می‌تواند بخرد.",
            },
          },
          howTo: [
            {
              en: "In Admin open **Inventory → Stock** (path `/inventory`).",
              fa: "در ادمین بروید **Inventory → Stock** (مسیر `/inventory`).",
            },
            {
              en: "If you are a **master** user, first choose the **Website** in the top selector — stock is per website.",
              fa: "اگر کاربر **مستر** هستید، اول از انتخاب‌گر بالا **وب‌سایت** را انتخاب کنید — موجودی برای هر سایت جداست.",
            },
            {
              en: "Use search on product name or SKU to find a row.",
              fa: "با جستجوی نام محصول یا SKU ردیف را پیدا کنید.",
            },
            {
              en: "Read the three numbers: On Hand, Reserved, Available. If Status is **Low**, plan a restock.",
              fa: "سه عدد را بخوانید: موجود، رزرو، قابل‌فروش. اگر وضعیت **Low** بود، برای تأمین برنامه‌ریزی کنید.",
            },
            {
              en: "To change stock: click **Adjust** → enter how many to add (`+5`) or remove (`-2`) → optional unit cost → write a short note → Save.",
              fa: "برای تغییر موجودی: **Adjust** → چند تا اضافه (`+5`) یا کم (`-2`) → هزینه واحد اختیاری → یک یادداشت کوتاه → Save.",
            },
            {
              en: "To see *why* a number changed yesterday, open **Stock Ledger** (`/inventory/movements`) from the button on this page.",
              fa: "برای فهمیدن *چرا* دیروز عدد عوض شده، از دکمه همین صفحه **Stock Ledger** (`/inventory/movements`) را باز کنید.",
            },
          ],
          sections: [
            {
              title: { en: "How stock connects to the rest of the shop", fa: "ارتباط موجودی با بقیه فروشگاه" },
              body: [
                {
                  en: "Think of three layers:",
                  fa: "سه لایه را جدا کنید:",
                },
              ],
              items: [
                {
                  en: "**Product (Catalog)** = the catalog card (name, photos, price fields). Without this, there is nothing to sell.",
                  fa: "**محصول (Catalog)** = کارت کاتالوگ (اسم، عکس، قیمت). بدون این چیزی برای فروش وجود ندارد.",
                },
                {
                  en: "**Vendor listing** = “this seller offers that product with X units.” Sellable stock is driven by these store listings.",
                  fa: "**لیستینگ فروشنده** = «این فروشنده این محصول را با X عدد می‌فروشد.» موجودی قابل‌فروش از همین لیستینگ‌ها می‌آید.",
                },
                {
                  en: "**Stock page** = the live scoreboard + manual corrections (Adjust) + link to the ledger history.",
                  fa: "**صفحه Stock** = تابلوی زنده + اصلاح دستی (Adjust) + لینک به تاریخچه دفتر.",
                },
              ],
              callout: {
                tone: "warn",
                text: {
                  en: "Common confusion: you created a product but customers still cannot buy it. Usually the listing/stock path was never filled, so Available stays 0.",
                  fa: "سردرگمی رایج: محصول ساختید ولی مشتری نمی‌تواند بخرد. معمولاً مسیر لیستینگ/موجودی پر نشده و Available صفر مانده است.",
                },
              },
            },
            {
              title: { en: "What the system does automatically", fa: "سیستم خودش چه کار می‌کند" },
              definitions: [
                {
                  term: { en: "Reserve", fa: "رزرو خودکار" },
                  def: {
                    en: "When an order holds stock (unpaid / in progress), Reserved goes up so two customers do not buy the last unit.",
                    fa: "وقتی سفارشی موجودی را نگه می‌دارد (پرداخت‌نشده / در جریان)، رزرو بالا می‌رود تا دو نفر آخرین عدد را همزمان نخرند.",
                  },
                },
                {
                  term: { en: "Release", fa: "آزادسازی" },
                  def: {
                    en: "If the order is cancelled or the hold expires, Reserved goes back down.",
                    fa: "اگر سفارش لغو شود یا مهلت نگه‌داشت تمام شود، رزرو پایین می‌آید.",
                  },
                },
                {
                  term: { en: "Sale", fa: "فروش / تحویل" },
                  def: {
                    en: "When the order is fulfilled, both On Hand and Reserved decrease (goods left the business).",
                    fa: "وقتی سفارش نهایی/تحویل می‌شود، هم موجود و هم رزرو کم می‌شوند (کالا از کسب‌وکار خارج شده).",
                  },
                },
                {
                  term: { en: "Adjust", fa: "تعدیل دستی" },
                  def: {
                    en: "Only when **you** click Adjust: you add or remove units and a history row is written.",
                    fa: "فقط وقتی **شما** Adjust می‌زنید: تعداد را زیاد/کم می‌کنید و یک ردیف تاریخچه ثبت می‌شود.",
                  },
                },
              ],
            },
            {
              title: { en: "When should I use Adjust?", fa: "کی باید Adjust بزنم؟" },
              items: [
                {
                  en: "Goods arrived from a supplier and you want stock to go up.",
                  fa: "کالا از تأمین‌کننده رسید و باید موجودی بالا برود.",
                },
                {
                  en: "Warehouse count does not match the screen (inventory count correction).",
                  fa: "شمارش انبار با صفحه یکی نیست (اصلاح شمارش).",
                },
                {
                  en: "Damage, loss, sample giveaway — stock must go down without a customer order.",
                  fa: "خراب شدن، گم شدن، نمونه اهدایی — موجودی باید بدون سفارش مشتری کم شود.",
                },
              ],
              callout: {
                tone: "",
                text: {
                  en: "Do **not** use Adjust to “simulate a sale”. Real sales should go through Orders so money, status, and stock stay consistent.",
                  fa: "برای «شبیه‌سازی فروش» از Adjust استفاده **نکنید**. فروش واقعی باید از Orders برود تا پول، وضعیت و موجودی با هم جور بمانند.",
                },
              },
            },
          ],
          tips: [
            {
              en: "Always write a **note** on Adjust (“received from Supplier X”, “damaged box #12”). Future-you will thank you.",
              fa: "روی Adjust حتماً **یادداشت** بنویسید («ورود از تأمین‌کننده فلان»، «کارتن خراب ۱۲»). بعداً خودتان ممنون می‌شوید.",
            },
            {
              en: "Unit cost is optional; fill it when you care about purchase cost later.",
              fa: "هزینه واحد اختیاری است؛ اگر بعداً به قیمت خرید اهمیت می‌دهید پر کنید.",
            },
            {
              en: "If two people Adjust the same SKU at the same second, one may need to retry — that is normal concurrency protection.",
              fa: "اگر دو نفر همزمان روی یک SKU Adjust بزنند، یکی ممکن است مجبور به تلاش دوباره شود — محافظت هم‌زمانی طبیعی است.",
            },
            {
              en: "Empty grid? Either wrong website selected, or no inventory rows exist yet (no listings/stock created).",
              fa: "جدول خالی است؟ یا وب‌سایت اشتباه انتخاب شده، یا هنوز ردیف موجودی ساخته نشده (لیستینگ/استوک نداده‌اید).",
            },
          ],
          relatedApi: ["inventory"],
          related: ["inventory-movements", "suppliers", "products", "vendors", "orders"],
          keywords: [
            {
              en: "inventory stock onhand reserved available warehouse sku adjust low",
              fa: "انبار موجودی رزرو قابل فروش تعدیل کمبود sku",
            },
          ],
        },
        {
          id: "inventory-movements",
          title: { en: "Stock ledger (Movements)", fa: "دفتر موجودی (حرکت‌ها)" },
          adminPath: "/inventory/movements",
          summary: {
            en: "The diary of stock: every time units go in or out, one line is written here. You can read it; you cannot edit it.",
            fa: "دفترچه خاطرات موجودی: هر بار که کالا وارد یا خارج می‌شود، یک خط اینجا ثبت می‌شود. فقط می‌خوانید؛ ویرایش نمی‌کنید.",
          },
          purpose: [
            {
              en: "**Why open this page?** When On Hand looks wrong, the ledger answers: *who/what changed it, when, and by how many?*",
              fa: "**چرا این صفحه را باز کنیم؟** وقتی موجود عجیب به نظر می‌رسد، دفتر جواب می‌دهد: *چه چیزی/چه زمانی/چند تا عوض شد؟*",
            },
            {
              en: "Each row is one movement: date, product, SKU, type, quantity, optional supplier, note.",
              fa: "هر ردیف یک حرکت است: تاریخ، محصول، SKU، نوع، تعداد، تأمین‌کننده (اگر باشد)، یادداشت.",
            },
          ],
          columns: [
            {
              term: { en: "Date", fa: "تاریخ" },
              def: {
                en: "When the movement was recorded.",
                fa: "زمان ثبت حرکت.",
              },
            },
            {
              term: { en: "Type", fa: "نوع" },
              def: {
                en: "**Purchase** goods in · **Sale** sold/fulfilled · **Adjustment** manual admin change · **Return** stock returned.",
                fa: "**Purchase** ورود کالا · **Sale** فروش/تحویل · **Adjustment** اصلاح دستی ادمین · **Return** برگشت موجودی.",
              },
            },
            {
              term: { en: "Quantity", fa: "تعداد" },
              def: {
                en: "How many units that movement moved.",
                fa: "چند واحد در آن حرکت جابه‌جا شده.",
              },
            },
            {
              term: { en: "Supplier / Note", fa: "تأمین‌کننده / یادداشت" },
              def: {
                en: "Extra context (who you bought from, why you adjusted).",
                fa: "زمینه اضافه (از چه کسی خریدید، چرا تعدیل کردید).",
              },
            },
          ],
          howTo: [
            {
              en: "Open **Inventory → Movements** (`/inventory/movements`), or the Stock Ledger button on the Stock page.",
              fa: "**Inventory → Movements** (`/inventory/movements`) را باز کنید، یا از دکمه Stock Ledger در صفحه Stock.",
            },
            {
              en: "Master users: pick the website first.",
              fa: "کاربر مستر: اول وب‌سایت را انتخاب کنید.",
            },
            {
              en: "Search/sort until you find the SKU or date you care about.",
              fa: "جستجو/مرتب‌سازی کنید تا SKU یا تاریخ موردنظر را پیدا کنید.",
            },
            {
              en: "If the history shows a bad Adjust, fix stock with a **new** Adjust on the Stock page (do not expect to edit old ledger lines).",
              fa: "اگر تاریخچه یک Adjust اشتباه نشان می‌دهد، موجودی را با یک Adjust **جدید** در صفحه Stock درست کنید (خطوط قدیمی دفتر را ویرایش نمی‌کنید).",
            },
          ],
          tips: [
            {
              en: "This page is read-only on purpose — the ledger is an audit log.",
              fa: "این صفحه عمداً فقط‌خواندنی است — دفتر، لاگ حسابرسی است.",
            },
            {
              en: "When numbers disagree with the warehouse, compare ledger lines day-by-day with physical count.",
              fa: "اگر عدد با انبار جور نیست، خطوط دفتر را روزبه‌روز با شمارش فیزیکی مقایسه کنید.",
            },
          ],
          relatedApi: ["inventory"],
          related: ["inventory-stock", "warehouses", "stock-documents", "suppliers", "orders"],
        },
        {
          id: "warehouses",
          title: { en: "Warehouses", fa: "انبارها" },
          adminPath: "/inventory/warehouses",
          summary: {
            en: "Physical warehouse locations and per-bin stock. When a site has at least one active warehouse, orders use the WMS path (outbound pick → post on ship).",
            fa: "محل‌های فیزیکی انبار و موجودی هر انبار. وقتی سایت حداقل یک انبار فعال دارد، سفارش‌ها مسیر WMS را می‌روند (برداشت خروجی → ثبت هنگام ارسال).",
          },
          access: {
            en: "warehouse.view to open; warehouse roles for receive/issue/approve/post on documents",
            fa: "warehouse.view برای دیدن؛ نقش‌های انبار برای دریافت/صدور/تأیید/ثبت اسناد",
          },
          purpose: [
            {
              en: "**WarehouseStock** is the physical book (on hand + reserved). Checkout reserves the site's own listing and then every active warehouse, the default one first. Stock in a second warehouse can complete the order. Each warehouse gets its own outbound pick.",
              fa: "**WarehouseStock** دفتر فیزیکی است (موجود + رزرو). هنگام checkout اول لیستینگ خود سایت رزرو می‌شود و بعد همه انبارهای فعال، از انبار پیش‌فرض. موجودی انبار دوم هم سفارش را پر می‌کند. برای هر انبار یک سند خروج جدا ساخته می‌شود.",
            },
            {
              en: "**InventoryItem** mirrors warehouse totals after stock documents are posted (and still holds reservations for open orders).",
              fa: "**InventoryItem** بعد از ثبت اسناد انبار با مجموع انبار همگام می‌شود (و رزرو سفارش‌های باز را نگه می‌دارد).",
            },
          ],
          howTo: [
            {
              en: "Open **Inventory → Warehouses**. Ensure a default MAIN warehouse exists (auto-created when WMS is first used).",
              fa: "**Inventory → Warehouses** را باز کنید. انبار پیش‌فرض MAIN را داشته باشید (با اولین استفاده WMS ساخته می‌شود).",
            },
            {
              en: "The list uses the shared admin grid: sort by Code, Name, Default, or Status. Open the filter row to search by code/name or restrict to default / active warehouses.",
              fa: "لیست از گرید مشترک ادمین استفاده می‌کند: مرتب‌سازی روی کد، نام، پیش‌فرض یا وضعیت. ردیف فیلتر را باز کنید تا با کد/نام جستجو کنید یا فقط انبار پیش‌فرض / فعال را ببینید.",
            },
            {
              en: "**New Warehouse** or the row edit icon opens a dialog for code, name, address, default, and active. Code must be unique on the site. Marking one warehouse as default clears default on the others.",
              fa: "**انبار جدید** یا آیکون ویرایش ردیف دیالوگ کد، نام، آدرس، پیش‌فرض و فعال را باز می‌کند. کد در سایت باید یکتا باشد. اگر یکی را پیش‌فرض کنید، پیش‌فرض بقیه برداشته می‌شود.",
            },
            {
              en: "Receive stock with **Inbound**. Posting it raises the one non-site seller listing to the warehouse on-hand total, so the goods are sellable. A site-linked seller is not overwritten. If several of your own sellers list the same variant, their quantities stay as you typed them. The line shows the variant barcode.",
              fa: "ورود کالا با سند **Inbound**. با ثبت آن، اگر فقط یک فروشندهٔ غیر از سایت لینک‌شده این کالا را دارد، موجودی قابل‌فروش او برابر موجود انبار می‌شود و کالا قابل فروش است. فروشندهٔ سایت لینک‌شده عوض نمی‌شود. اگر چند فروشندهٔ خودتان همان تنوع را دارند، تعدادشان همان است که تایپ کرده‌اید. بارکد تنوع روی خط سند دیده می‌شود.",
            },
          ],
          tips: [
            {
              en: "Ship is blocked when on-hand across all active warehouses is short. An inbound with a unit cost debits inventory (1400) and credits accounts payable (2100). A supplier on that document opens an unpaid settlement on Finance → Settlement balances; paying it only posts the cash, not a second inventory credit. A count or adjustment moves inventory against other income (up) or cost of goods (down) and does not open a supplier bill. The unit cost is the site currency. Dollars are that amount divided by the site USD rate, and a missing rate stores no dollars.",
              fa: "اگر موجود همه انبارهای فعال کم باشد، ارسال قفل می‌شود. ورود با بهای واحد، موجودی (۱۴۰۰) را بدهکار و حساب‌های پرداختنی (۲۱۰۰) را بستانکار می‌کند. اگر روی سند تأمین‌کننده باشد، یک تسویه باز در مالی → مانده تسویه ساخته می‌شود. پرداخت آن فقط همان نقد است و موجودی را دوباره بستانکار نمی‌کند. شمارش یا تعدیل، موجودی را در برابر سایر درآمدها (افزایش) یا بهای تمام‌شده (کاهش) جابه‌جا می‌کند و بدهی تأمین‌کننده نمی‌سازد. بهای واحد ارز سایت است. دلار همان مبلغ تقسیم بر نرخ دلار سایت است و اگر نرخ نباشد دلاری ذخیره نمی‌شود.",
            },
          ],
          related: ["stock-documents", "warehouse-tasks", "inventory-stock", "orders", "payments-refunds"],
        },
        {
          id: "stock-documents",
          title: { en: "Stock documents", fa: "اسناد انبار" },
          adminPath: "/inventory/stock-documents",
          summary: {
            en: "WMS documents: Inbound, Outbound, Transfer, Adjustment, Count. Customer product returns live on **Customer returns**. Only **Posted** docs change balances. The list uses the shared admin grid (sort/filter).",
            fa: "اسناد WMS: ورود، خروج، انتقال، تعدیل، شمارش. برگشت کالای مشتری در **برگشت مشتری** است. فقط اسناد **Posted** موجودی را عوض می‌کنند. لیست از گرید مشترک ادمین است (سورت/فیلتر).",
          },
          purpose: [
            {
              en: "Lifecycle: Draft → Submitted → Approved (Ready to pick) → Posted (or Rejected / Cancelled).",
              fa: "چرخه: Draft → Submitted → Approved (آماده برداشت) → Posted (یا Rejected / Cancelled).",
            },
            {
              en: "Paid orders auto-create **Submitted Outbound** picks. Shipping posts them. Refund after ship auto-creates **Return** with QC (Sellable / Defective).",
              fa: "سفارش پرداخت‌شده خودکار **Outbound Submitted** می‌سازد. ارسال آن را Post می‌کند. استرداد بعد از ارسال **Return** با QC (سالم / معیوب) می‌سازد.",
            },
          ],
          howTo: [
            {
              en: "Open a document → set QC on return lines → Approve / Post to stock. Attach packing slips via **Upload scan**.",
              fa: "سند را باز کنید → QC خطوط برگشت را بگذارید → Approve / Post. برگه بسته‌بندی را با **Upload scan** پیوست کنید.",
            },
            {
              en: "**Transfer:** pick From + To warehouses → Create transfer → add lines (qty). **Count:** pick warehouse → Physical count (loads book on-hand) → edit Counted → Variance = Counted − Book posts as adjustment only.",
              fa: "**انتقال:** انبار مبدأ/مقصد → Create transfer → افزودن خطوط. **شمارش:** انبار → Physical count (بارگذاری موجودی دفتری) → Counted را اصلاح کنید → Variance = Counted − Book فقط اختلاف را Post می‌کند.",
            },
            {
              en: "Set **condition** on each return line: New, Like new, Open box, Display, Used, Defective. Non-new (except Defective) **require a health grade** A–F. New restocks original listing; Open box / Display / Used restock a used-channel listing and map the product to category slug `used-goods`; Defective is scrap-only.",
              fa: "روی هر خط برگشت **وضعیت** بگذارید: نو، در حد نو، جعبه باز، ویترینی، کارکرده، معیوب. غیر از نو (به‌جز معیوب) **گرید سلامت A–F اجباری** است. نو → لیستینگ اصلی؛ جعبه باز/ویترینی/کارکرده → لیستینگ کانال کارکرده + دسته `used-goods`؛ معیوب فقط ضایعات.",
            },
            {
              en: "Submit/approve/post warehouse docs notify members with warehouse roles (in-app + email + WhatsApp when gateway configured).",
              fa: "Submit/Approve/Post اسناد انبار به نقش‌های انبار نوتیف می‌دهد (داخل ادمین + ایمیل + واتساپ در صورت پیکربندی).",
            },
          ],
          related: ["customer-returns", "warehouses", "warehouse-tasks", "orders", "payments-refunds", "inventory-stock"],
        },
        {
          id: "customer-returns",
          title: { en: "Customer returns", fa: "برگشت مشتری" },
          adminPath: "/inventory/returns",
          summary: {
            en: "Storefront + admin RMA: customer opens a **pre-request** (reason, photos, description, selected lines, **who pays return shipping**). Admin reviews, sets the **approved refund per unit**, shipping cost, and after receive the **item condition + warehouse**. Completing the return posts site profit/loss to the ledger.",
            fa: "برگشت از سایت و ادمین: مشتری **پیش‌درخواست** می‌دهد (علت، عکس، توضیح، خطوط، **چه کسی هزینه ارسال را می‌دهد**). ادمین مبلغ تأیید هر واحد، هزینه حمل، و بعد از دریافت **وضعیت کالا + انبار** را می‌گذارد. تکمیل برگشت سود/زیان سایت را در دفتر ثبت می‌کند.",
          },
          access: {
            en: "warehouse.view to open; warehouse.receive / issue / approve / post for the warehouse steps; payments.refund to refund",
            fa: "warehouse.view برای دیدن؛ receive/issue/approve/post برای مراحل انبار؛ payments.refund برای استرداد",
          },
          purpose: [
            {
              en: "You can start from the goods (this page) instead of refunding first. If a refund already created a Return, it opens here too.",
              fa: "می‌توانید از کالا شروع کنید (این صفحه) به‌جای استرداد اول. اگر استرداد قبلاً سند برگشت ساخته باشد، همان اینجا باز می‌شود.",
            },
            {
              en: "Steps: Registered (Draft) → Receive at QC (Submit) → set condition/grade → Approve → Post to warehouse → Refund (wallet / bank / cash).",
              fa: "مراحل: ثبت (Draft) → دریافت QC (Submit) → وضعیت/گرید → Approve → Post به انبار → استرداد (کیف پول / بانک / نقد).",
            },
          ],
          howTo: [
            {
              en: "Set the return window on **Websites → edit**: days after **ship date** or **delivered** status. Partial qty is allowed; leftover units can be returned later.",
              fa: "مهلت برگشت را در **وب‌سایت → ویرایش** بگذارید: چند روز بعد از **تاریخ ارسال** یا وضعیت **تحویل**. تعداد جزئی مجاز است؛ باقی‌مانده بعداً هم برمی‌گردد.",
            },
            {
              en: "Open **Inventory → Customer returns**. Who pays shipping is a dropdown: **customer**, **50/50**, **seller**, or **drop-off at a store/center**. Enter the carrier cost so ledgers can split it. After receive, set condition/grade and the restock warehouse. Completing the RMA stores recovered inventory − refund − site shipping as site profit or loss.",
              fa: "**Inventory → برگشت مشتری**. پرداخت‌کننده حمل از دراپ‌داون است: **مشتری**، **۵۰/۵۰**، **فروشنده**، یا **تحویل به مرکز/مغازه**. مبلغ حمل را بگذارید تا در حساب‌ها درست تقسیم شود. بعد از دریافت وضعیت/گرید و انبار را مشخص کنید. تکمیل برگشت (موجودی برگشتی − استرداد − سهم حمل سایت) را به‌عنوان سود یا زیان سایت نگه می‌دارد.",
            },
            {
              en: "After the customer ships (or drops off), mark received with **condition + warehouse**. Tracking can be updated until received. If the return window has ended, an **acknowledgment checkbox** is required to accept the RMA anyway.",
              fa: "بعد از ارسال مشتری (یا تحویل به مرکز)، دریافت را با **وضعیت کالا + انبار** بزنید. کد رهگیری تا دریافت قابل به‌روزرسانی است. اگر مهلت برگشت تمام شده، **چک‌باکس تأیید اطلاع از اتمام مهلت** لازم است.",
            },
          ],
          related: ["stock-documents", "orders", "payments-refunds", "warehouses"],
        },
        {
          id: "warehouse-tasks",
          title: { en: "My warehouse tasks", fa: "کارهای من (انبار)" },
          adminPath: "/inventory/my-tasks",
          summary: {
            en: "Same screen as **My tasks** (`/tasks`), second tab: outbound pick queue (**Submitted** / **Ready to pick**).",
            fa: "همان صفحه **کارهای من** (`/tasks`)، تب دوم: صف برداشت خروجی (**Submitted** / **Ready to pick**).",
          },
          howTo: [
            {
              en: "Open the **Staff tasks** tab to create work for yourself (or colleagues with `tasks.manage`). Link to inbound, outbound, orders, returns, …",
              fa: "تب **تسک‌های پرسنل** را باز کنید و برای خودتان بسازید (یا با `tasks.manage` به همکاران). می‌توانید به ورود/خروج انبار، سفارش، برگشت و … وصل کنید.",
            },
            {
              en: "Warehouse pick chips: **Ready to pick** to approve → **Pick & post** when goods leave the bin.",
              fa: "چیپ‌های برداشت انبار: **Ready to pick** برای تأیید → **Pick & post** وقتی کالا از قفسه خارج شد.",
            },
            {
              en: "Open the linked order if stock is missing — ship will stay blocked until inbound restock or customer refund.",
              fa: "اگر موجودی نیست سفارش را باز کنید — ارسال تا inbound یا استرداد مشتری قفل می‌ماند.",
            },
          ],
          related: ["staff-tasks", "stock-documents", "warehouses", "orders"],
        },
        {
          id: "suppliers",
          title: { en: "Suppliers", fa: "تأمین‌کنندگان" },
          adminPath: "/inventory/suppliers",
          summary: {
            en: "Address book of companies you buy stock from (and some tax counterparties). Not the stock quantities themselves.",
            fa: "دفترچه آدرس شرکت‌هایی که از آن‌ها کالا می‌خرید (و بعضی طرف‌های مالیاتی). خودِ تعداد موجودی اینجا نیست.",
          },
          purpose: [
            {
              en: "**Simple idea:** Stock = how many units. Suppliers = **who** you buy those units from.",
              fa: "**ایده ساده:** Stock = چند تا دارید. Suppliers = **از چه کسی** می‌خرید.",
            },
            {
              en: "You store name, type, tax/VAT IDs, phone, active flag — so movements and settlements can point to a real counterparty.",
              fa: "نام، نوع، شناسه مالیات/VAT، تلفن، فعال بودن را نگه می‌دارید تا حرکت‌های موجودی و تسویه‌ها به یک طرف واقعی وصل شوند.",
            },
          ],
          howTo: [
            {
              en: "Open **Inventory → Suppliers** (`/inventory/suppliers`).",
              fa: "**Inventory → Suppliers** (`/inventory/suppliers`) را باز کنید.",
            },
            {
              en: "Click **New Supplier**, fill identity + tax fields you need, save.",
              fa: "**New Supplier**، مشخصات و فیلدهای مالیاتی لازم را پر کنید، ذخیره.",
            },
            {
              en: "Later, when stock arrives, you still change quantities on **Stock → Adjust**; the supplier record is the company card behind that purchase story.",
              fa: "بعداً وقتی کالا می‌رسد، تعداد را همچنان در **Stock → Adjust** عوض می‌کنید؛ رکورد تأمین‌کننده کارت شرکت پشت آن داستان خرید است.",
            },
          ],
          tips: [
            {
              en: "Do not confuse **Suppliers** (you buy from them) with **Vendors** (they sell on your marketplace).",
              fa: "**Suppliers** (از آن‌ها می‌خرید) را با **Vendors** (روی مارکت‌پلیس شما می‌فروشند) قاطی نکنید.",
            },
          ],
          related: ["inventory-stock", "inventory-movements", "settlements", "tax"],
        },
      ],
    },

    /* ───────────────────── Finance ledger ───────────────────── */
    {
      id: "finance-ledger",
      title: { en: "Finance", fa: "مالی" },
      summary: {
        en: "Operational money ledger, settlements, payments.",
        fa: "دفتر کل عملیاتی پول، تسویه، پرداخت‌ها.",
      },
      pages: [
        {
          id: "ledger",
          title: { en: "Financial ledger", fa: "دفتر کل مالی" },
          adminPath: "/finance/ledger",
          summary: {
            en: "All inflows/outflows and invoice components: payment, shipping, markup, line revenue/cost/profit, vendor settlement, refunds, additional charges. Date+time separate. Editable rows keep history.",
            fa: "همه دریافت/پرداخت و اجزای فاکتور: پرداخت، ارسال، روکشی، درآمد/هزینه/سود خط، تسویه فروشنده، استرداد، هزینه اضافه. تاریخ و زمان جدا. ویرایش تاریخچه نگه می‌دارد.",
          },
          purpose: [
            {
              en: "Report every money behavior on the site without locking transaction types (string codes).",
              fa: "گزارش هر رفتار پولی سایت بدون محدود کردن نوع تراکنش (کد رشته‌ای).",
            },
            {
              en: "Invoice screen shows final totals + additional charges; tax flag per line.",
              fa: "صفحه سفارش جمع نهایی + هزینه اضافه را نشان می‌دهد؛ پرچم مالیات روی هر خط.",
            },
          ],
          howTo: [
            {
              en: "Open Finance → Financial ledger. Filter by date/type. Paid orders auto-post a breakdown.",
              fa: "Finance → Financial ledger. فیلتر تاریخ/نوع. سفارش‌های پرداخت‌شده breakdown می‌گیرند.",
            },
            {
              en: "On an order, open Financial breakdown to review components; use Additional charge for extra amounts. Sellers open My settlements (vendor-visible amounts only). Ledger rows are created automatically when payment is recorded — no backfill UI. Rent, a bank fee, or income with no order is typed on **Journals**, not on this ledger.",
              fa: "روی سفارش Financial breakdown را برای اجزا ببینید؛ برای مبلغ اضافه Additional charge. فروشنده: My settlements (فقط مبلغ تسویه). ردیف‌های دفتر کل با ثبت پرداخت خودکار ساخته می‌شوند — بدون UI بازسازی سفارش‌های قدیم. اجاره، کارمزد بانک، یا درآمد بدون سفارش را در **دفتر روزنامه** می‌نویسید، نه در این دفتر.",
            },
          ],
          related: ["journals", "orders", "settlements", "payments"],
        },
      ],
    },

    /* ───────────────────── Orders & Support ───────────────────── */
    {
      id: "orders-support",
      title: { en: "Orders & support", fa: "سفارش و پشتیبانی" },
      summary: {
        en: "Order lifecycle, invoices, support desk and tickets.",
        fa: "چرخه عمر سفارش، فاکتور، میز پشتیبانی و تیکت.",
      },
      pages: [
        {
          id: "orders",
          title: { en: "Orders", fa: "سفارش‌ها" },
          adminPath: "/orders",
          summary: {
            en: "List, create, and manage customer orders: manual social/offline orders, markups, payments with receipts, address print labels, tax reporting flags, status, refunds, invoice.",
            fa: "فهرست، ثبت و مدیریت سفارش مشتری: سفارش دستی شبکه‌های اجتماعی/آفلاین، روکشی، پرداخت با فیش، برچسب آدرس، پرچم مالیات، وضعیت، استرداد، فاکتور.",
          },
          purpose: [
            {
              en: "Operational backbone of commerce after checkout — and for Instagram/WhatsApp/card-to-card sales entered by admin.",
              fa: "ستون فقرات عملیاتی فروش بعد از تسویه — و برای فروش اینستاگرام/واتساپ/کارت‌به‌کارت که ادمین ثبت می‌کند.",
            },
            {
              en: "Status history tracks every transition; payments/refunds and sales channel attach here.",
              fa: "تاریخچه وضعیت هر انتقال را نگه می‌دارد؛ پرداخت/استرداد و کانال فروش اینجا وصل می‌شود.",
            },
          ],
          howTo: [
            {
              en: "Open **Inventory → Orders**, filter by status/date. Use **Create order** (orders.edit) for offline channels.",
              fa: "**Inventory → سفارش‌ها** را باز کنید، بر اساس وضعیت/تاریخ فیلتر کنید. برای کانال‌های آفلاین **ثبت سفارش** (orders.edit) را بزنید.",
            },
            {
              en: "**Create order** flow: pick or register customer → add catalog products (**variant picker** when several variants; **no listing** still allowed without stock) or a **free-form item** (title/price only) → charged vs catalog price (markup / روکشی) → address → shipping → sales channel → report-to-tax → optional payment (card-to-card + receipt, cash, COD).",
              fa: "روند **ثبت سفارش**: انتخاب یا ثبت مشتری → محصول کاتالوگ (**انتخاب واریانت** اگر چندتاست؛ بدون listing هم مجاز بدون موجودی) یا **آیتم آزاد** (فقط عنوان/قیمت) → قیمت دریافتی در برابر کاتالوگ (روکشی) → آدرس → ارسال → کانال → مالیات → پرداخت اختیاری (کارت‌به‌کارت + فیش، نقد، COD).",
            },
            {
              en: "Open an order to review items (catalog / charged / markup), shipping address, totals, payments, channel, tax flag, and history. Click a catalog line title to open **product preview** (works for unpublished products; `?variantId=` highlights the ordered variant).",
              fa: "یک سفارش را برای اقلام (کاتالوگ / دریافتی / روکشی)، آدرس ارسال، جمع‌ها، پرداخت‌ها، کانال، پرچم مالیات و تاریخچه باز کنید. روی عنوان خط کاتالوگ کلیک کنید تا **پیش‌نمایش محصول** باز شود (حتی unpublished؛ `?variantId=` واریانت سفارش را مشخص می‌کند).",
            },
            {
              en: "When ZarinPal, PayPal, Stripe, Saman, or DigiPay reports a fee, it is stored on the payment. A merchant-borne fee is a cost of that invoice (operating expense 5600, cash reduced by the fee). A ZarinPal fee the customer paid on top is stored and is not a cost.",
              fa: "وقتی زرین‌پال، پی‌پال، استرایپ، سامان یا دیجی‌پی کارمزد برگردانند، روی پرداخت ذخیره می‌شود. کارمزدی که از فروشنده کم شده هزینه همان فاکتور است (هزینه عملیاتی ۵۶۰۰، و صندوق به اندازه کارمزد کمتر). کارمزد زرین‌پال که مشتری جدا پرداخته ذخیره می‌شود و هزینه نیست.",
            },
            {
              en: "Use **Shipping label** to print receiver name, phone, and address for fulfillment.",
              fa: "با **برچسب ارسال** نام گیرنده، تلفن و آدرس را برای بسته‌بندی چاپ کنید.",
            },
            {
              en: "On the order or **Invoice** page, set **Preparation status** (warehouse), **Shipping status**, and **Tracking code** (up to 100 chars). Customers see these on their account order detail. Saving can sync main order status (Paid→Processing, Processing→Shipped, Shipped→Completed).",
              fa: "در صفحه سفارش یا **فاکتور** وضعیت **آماده‌سازی** (انبار)، **وضعیت ارسال** و **کد پیگیری** (تا ۱۰۰ کاراکتر) را ست کنید. مشتری این‌ها را در جزئیات سفارش حساب کاربری می‌بیند. ذخیره می‌تواند وضعیت اصلی سفارش را هم هم‌راستا کند (Paid→Processing، Processing→Shipped، Shipped→Completed).",
            },
            {
              en: "When a **tracking code** is set or changed, the customer is notified on every **configured** channel: **email** (template `OrderShipped`, Sales account), **SMS**, and **WhatsApp**. Message language follows the website **default language** (built-in FA/EN). SMS/WhatsApp only send if a real provider is registered (`ISmsSender` / `IWhatsAppSender` with `IsConfigured = true`); stubs log only.",
              fa: "با **ست یا تغییر کد پیگیری**، مشتری روی هر کانال **فعال** خبر می‌گیرد: **ایمیل** (قالب `OrderShipped`، حساب Sales)، **SMS** و **واتساپ**. زبان پیام = **زبان پیش‌فرض** وب‌سایت (FA/EN داخلی). SMS/واتساپ فقط اگر provider واقعی ثبت شده باشد (`IsConfigured = true`)؛ stub فقط لاگ می‌کند.",
            },
            {
              en: "Use Change Status only with valid transitions for your process (paid → processing → shipped → …).",
              fa: "Change Status را فقط با انتقال‌های معتبر فرایند خودتان بزنید (پرداخت‌شده → پردازش → ارسال → …).",
            },
            {
              en: "**Cancel is blocked** after payment capture or shipment so money and warehouse stay aligned. Unpaid pending orders can still cancel (releases reservations). After pay/ship use **Refund**.",
              fa: "**لغو بعد از دریافت وجه یا ارسال قفل است** تا پول و انبار هم‌خوان بمانند. سفارش unpaid/pending هنوز لغو می‌شود (آزادسازی رزرو). بعد از پرداخت/ارسال از **Refund** استفاده کنید.",
            },
            {
              en: "**Record payment received** (needs payments.verify): offline COD, cash, POS, or **bank/card-to-card** with optional bank account + receipt file. Creates a Paid payment and moves PendingPayment → Paid.",
              fa: "**ثبت دریافت وجه** (نقش payments.verify): COD، نقد، کارتخوان، یا **کارت‌به‌کارت/بانکی** با حساب و فیش اختیاری. پرداخت Paid می‌سازد و PendingPayment → Paid می‌کند.",
            },
            {
              en: "**Refund** (needs payments.refund): after a Paid payment exists — amount is in **order/payment currency** (site money, e.g. IRR), never forced to USD. Wallet credit, bank queue, or cash hand-back. After ship, auto-creates a warehouse **Return** for QC + restock. Ship is blocked when warehouse stock is short — restock or refund.",
              fa: "**برگشت وجه** (نقش payments.refund): بعد از پرداخت Paid — مبلغ با **ارز سفارش/پرداخت** (ارز سایت، مثلاً ریال) است، نه اجباری دلار. اعتبار کیف پول، صف بانکی، یا برگشت نقدی. بعد از ارسال، سند **Return** انبار برای QC و برگشت موجودی ساخته می‌شود. اگر موجودی انبار کم باشد ارسال قفل است — تأمین یا استرداد.",
            },
            {
              en: "**COGS in GL** posts when stock leaves (WMS outbound **Post** on ship, or non-WMS fulfill on payment). Product cost on the payment ledger is analytical only. Sellable return posts reverse COGS so inventory books match the warehouse.",
              fa: "**بهای تمام‌شده در دفترکل** وقتی کالا از انبار خارج می‌شود ثبت می‌شود (Post خروجی WMS هنگام ارسال، یا fulfill غیر-WMS هنگام پرداخت). هزینه کالا روی لجر پرداخت فقط تحلیلی است. برگشت سالم COGS را برمی‌گرداند تا دفتر با انبار یکی شود.",
            },
            {
              en: "Open **Invoice** for a framed customer document (margins/borders). Lines show **product code** (`DN-42` = site prefix + ProductID) and link to **product preview**. From the same page set preparation / shipping status and tracking code. Print PDF, or **email / WhatsApp**. Charged unit prices only — markup is folded into price. Orders with **Report to tax = No** are excluded from the VAT report.",
              fa: "از **فاکتور** سند مشتری با حاشیه و قاب را باز کنید. روی خطوط **کد کالا** (`DN-42`) و لینک **پیش‌نمایش محصول** می‌آید. از همان صفحه وضعیت آماده‌سازی/ارسال و کد پیگیری را ست کنید. Print PDF یا **ایمیل / واتساپ**. فقط قیمت فروش — مارک‌آپ داخل قیمت است. سفارش‌هایی که **اعلام به مالیات = خیر** دارند در گزارش VAT نمی‌آیند.",
            },
          ],
          tips: [
            {
              en: "Website setting **Report offline / social orders to tax by default** controls the default for non-online admin orders (can override per order).",
              fa: "تنظیم وب‌سایت **اعلام پیش‌فرض سفارش‌های آفلاین/اجتماعی به مالیات** پیش‌فرض سفارش‌های غیراینترنتی ادمین را می‌سازد (هر سفارش قابل override است).",
            },
            {
              en: "Stock reservation/sale movements follow pay → pick → ship → refund/return. Cancel after money/stock-out is blocked; use Refund. Ship is blocked when warehouse stock is insufficient (inbound restock or refund).",
              fa: "رزرو/فروش: پرداخت → برداشت → ارسال → استرداد/برگشت. لغو بعد از پول/خروج انبار قفل است؛ Refund بزنید. اگر موجودی انبار کم باشد ارسال قفل است (inbound یا استرداد).",
            },
            {
              en: "COD collection should be recorded with method Cash on delivery so finance reports stay accurate.",
              fa: "وصول پرداخت در محل را با روش Cash on delivery ثبت کنید تا گزارش مالی دقیق بماند.",
            },
          ],
          relatedApi: ["orders", "checkout", "payments"],
          related: ["payments", "payments-refunds", "inventory-stock", "warehouses", "stock-documents", "shipping", "support-desk", "coupons", "websites", "tax"],
        },
        {
          id: "support-desk",
          title: { en: "Support desk", fa: "میز پشتیبانی" },
          adminPath: "/support",
          summary: {
            en: "Support workspace overview for customer care operations.",
            fa: "نمای کلی فضای پشتیبانی برای مراقبت از مشتری.",
          },
          purpose: {
            en: "Entry point for support agents — Customer 360 (orders, tickets, returns, contact messages, wallet) plus stats.",
            fa: "نقطه ورود پشتیبان‌ها — پرونده مشتری (سفارش، تیکت، برگشت، پیام تماس، کیف پول) و آمار.",
          },
          howTo: [
            {
              en: "Look up the customer by mobile, or open a ticket from the queue — **Customer 360** shows purchases, tickets, returns, and contact form history.",
              fa: "مشتری را با موبایل پیدا کنید، یا تیکت را از صف باز کنید — **Customer 360** خریدها، تیکت‌ها، برگشت‌ها و سابقه فرم تماس را نشان می‌دهد.",
            },
            {
              en: "Storefront tickets (channel **Website**) land in the same queue as phone tickets; they stay unassigned until an agent claims them.",
              fa: "تیکت‌های فروشگاه (کانال **Website**) در همان صف تماس‌ها می‌آیند و تا وقتی پشتیبان برندارد بدون مسئول می‌مانند.",
            },
            {
              en: "After looking up a customer, open the **Wallet / transactions** tab to see balances and ledger rows (including admin-registered deposits and payouts).",
              fa: "بعد از پیدا کردن مشتری، تب **کیف پول / تراکنش‌ها** را باز کنید تا مانده و دفتر (از جمله واریز و برداشت ثبت‌شده ادمین) را ببینید.",
            },
          ],
          related: ["support-tickets", "orders", "contact-messages", "wallets", "wallet-detail"],
        },
        {
          id: "support-tickets",
          title: { en: "Support tickets / sessions", fa: "تیکت‌ها / نشست‌های پشتیبانی" },
          adminPath: "/support/tickets",
          summary: {
            en: "Ticket/session list and detail. Includes storefront tickets the customer opened from **My account → Support tickets** (or **Get support** on an order).",
            fa: "فهرست تیکت/نشست و جزئیات. شامل تیکت‌هایی که مشتری از **حساب من → تیکت پشتیبانی** (یا **Get support** روی سفارش) ثبت کرده.",
          },
          purpose: {
            en: "Track conversations with customers until resolution.",
            fa: "پیگیری گفتگو با مشتری تا حل شدن.",
          },
          howTo: [
            {
              en: "Open the queue, claim/update status, document the resolution.",
              fa: "صف را باز کنید، وضعیت را به‌روز کنید، راه‌حل را مستند کنید.",
            },
          ],
          related: ["support-desk", "orders", "email-templates"],
          relatedApi: ["support-tickets"],
        },
      ],
    },

    /* ───────────────────── Finance ───────────────────── */
    {
      id: "finance",
      title: { en: "Finance", fa: "مالی" },
      summary: {
        en: "Payments, refunds, wallets, settlements, banks, currencies, rates.",
        fa: "پرداخت، استرداد، کیف پول، تسویه، بانک، ارز، نرخ.",
      },
      pages: [
        {
          id: "payments",
          title: { en: "Payments", fa: "پرداخت‌ها" },
          adminPath: "/payments",
          summary: {
            en: "Bank-transfer receipt queue plus admin-registered wallet deposits (no order). Offline/COD for orders is still recorded on the order detail page.",
            fa: "صف فیش کارت‌به‌کارت به‌علاوه واریز دستی به کیف پول (بدون سفارش). نقد/پرداخت در محل سفارش همچنان از جزئیات سفارش ثبت می‌شود.",
          },
          purpose: {
            en: "Confirm customer-uploaded bank receipts, and register money already received for a customer wallet (invoice photo + description, labeled as registered by admin).",
            fa: "تأیید فیش بانکی مشتری، و ثبت پولی که برای کیف پول مشتری گرفته شده (عکس فاکتور + توضیحات، با برچسب ثبت دستی ادمین).",
          },
          howTo: [
            {
              en: "Use **Register deposit** to credit a customer wallet: pick customer, amount, company bank account, description, and optional receipt. Creates a Paid payment labeled *Registered by admin*.",
              fa: "با **ثبت واریز** کیف پول مشتری را شارژ کنید: مشتری، مبلغ، حساب بانکی شرکت، توضیحات و فیش اختیاری. پرداخت Paid با برچسب *ثبت‌شده توسط ادمین* ساخته می‌شود.",
            },
            {
              en: "Open Payments queue, inspect each pending bank receipt, approve or reject.",
              fa: "صف Payments را باز کنید، هر فیش بانکی معلق را ببینید، تأیید یا رد کنید.",
            },
            {
              en: "Approvals mark the payment Paid and advance the order; rejections leave the order unpaid.",
              fa: "تأیید پرداخت را Paid و سفارش را جلو می‌برد؛ رد سفارش را unpaid نگه می‌دارد.",
            },
            {
              en: "Attach extra scans on the queue row with **Upload scan** (one step) or from media library — not only from the order detail page.",
              fa: "اسکن اضافه را مستقیم روی ردیف صف با **Upload scan** (یک‌مرحله‌ای) یا از کتابخانه رسانه پیوست کنید — نه فقط از جزئیات سفارش.",
            },
            {
              en: "For COD/cash/POS collection, open the order and use **Record payment received** (payments.verify) — not this queue.",
              fa: "برای وصول COD/نقد/کارتخوان، سفارش را باز کنید و **ثبت دریافت وجه** (payments.verify) را بزنید — نه این صف.",
            },
          ],
          related: ["payment-gateways", "orders", "payments-refunds", "bank-accounts", "wallets", "withdrawals"],
        },
        {
          id: "payment-gateways",
          title: { en: "Payment gateways", fa: "درگاه‌های پرداخت" },
          adminPath: "/finance/payment-gateways",
          access: { en: "payments.verify", fa: "payments.verify" },
          summary: {
            en: "Per-website online gateways. Credentials are stored as JSON, the same way storage backends are. Checkout only lists an active gateway that has its credentials.",
            fa: "درگاه آنلاین هر سایت. اعتبارنامه مثل استوریج به صورت JSON ذخیره می‌شود. تسویه فقط درگاه فعال و کامل را نشان می‌دهد.",
          },
          purpose: {
            en: "Connect each website to its own bank, aggregator, or Iranian installment provider without a code change. The same provider class starts the payment, verifies it server to server, and — when return-to-card is on — sends a refund back to the card.",
            fa: "هر سایت را بدون تغییر کد به بانک، واسط یا خرید اقساطی ایرانی خودش وصل کنید. همان کلاس درگاه پرداخت را شروع می‌کند، سرور به سرور تأیید می‌کند، و اگر برگشت به کارت روشن باشد استرداد را به همان کارت برمی‌گرداند.",
          },
          howTo: [
            {
              en: "Open **Payment gateways**, pick the website if you are on website 1, and add a row. Choose the provider, give it a name, and fill the typed credential fields. They are saved into `SettingsJSON`.",
              fa: "**درگاه‌های پرداخت** را باز کنید، اگر روی سایت ۱ هستید سایت را انتخاب کنید و یک ردیف اضافه کنید. تأمین‌کننده و نام را بگذارید و فیلدهای اعتبارنامه را پر کنید. در `SettingsJSON` ذخیره می‌شوند.",
            },
            {
              en: "Turn **Test** on for a sandbox terminal. Test mode refuses a high amount before the bank is called: under 50,000 Rial, under 5,000 Toman, under 10 TRY, and under 1 for USD, EUR, GBP and the other majors. Live mode accepts any amount. Iranian bank test mode uses the official host plus a test terminal.",
              fa: "برای ترمینال آزمایشی **Test** را روشن کنید. حالت تست قبل از بانک مبلغ بالا را رد می‌کند: زیر ۵۰هزار ریال، زیر ۵هزار تومان، زیر ۱۰ لیر، و زیر ۱ برای دلار و یورو و پوند و بقیه ارزهای اصلی. حالت واقعی هر مبلغی را می‌پذیرد. تست بانک ایرانی همان آدرس رسمی به‌اضافه ترمینال آزمایشی است.",
            },
            {
              en: "IBAN shares are optional and must add up to 100 percent. ZarinPal keeps the last IBAN with the merchant and sends the earlier ones as wages. Saman and Mellat send every share. Other providers refuse to start a payment when shares are saved. Which share is principal and which is profit is decided later.",
              fa: "سهم شبا اختیاری است و باید جمعش ۱۰۰ درصد شود. زرین‌پال آخرین شبا را برای پذیرنده نگه می‌دارد و قبلی‌ها را به عنوان کارمزد می‌فرستد. سامان و ملت همه سهم‌ها را می‌فرستند. بقیه درگاه‌ها اگر سهم ذخیره شده باشد پرداخت را شروع نمی‌کنند. اینکه کدام سهم اصل است و کدام سود، بعداً تعیین می‌شود.",
            },
            {
              en: "Turn **Return to card** on when a refund must go back to the same card. The gateway is called before the local refund is saved. A refusal does not complete the refund. Wallet refunds stay on the wallet. ZarinPal, Saman and Mellat return the whole charge, so a partial amount is refused while this switch is on.",
              fa: "**برگشت به کارت** را وقتی روشن کنید که استرداد باید به همان کارت برگردد. درگاه قبل از ثبت استرداد محلی صدا زده می‌شود. رد شدن، استرداد را کامل نمی‌کند. استرداد کیف پول محلی می‌ماند. زرین‌پال، سامان و ملت کل مبلغ را برمی‌گردانند، پس با روشن بودن این کلید مبلغ جزئی رد می‌شود.",
            },
            {
              en: "A reported gateway fee is saved on the payment. On an order it is posted as a cost of that invoice. The customer still paid the invoice total; the bank settles the total minus the fee.",
              fa: "کارمزدی که درگاه اعلام کند روی پرداخت ذخیره می‌شود. اگر پرداخت برای سفارش باشد، هزینه همان فاکتور ثبت می‌شود. مشتری همان جمع فاکتور را داده؛ بانک جمع را منهای کارمزد واریز می‌کند.",
            },
            {
              en: "Mellat and Yapi Kredi answer the start call with `method: POST` and form fields. The storefront must submit that form; opening `redirectUrl` alone is not enough. Yapi Kredi also needs the card on the start call (it is not stored) and the shop server's IP whitelisted at the bank.",
              fa: "ملت و یاپیکردی شروع پرداخت را با `method: POST` و فیلدهای فرم جواب می‌دهند. استورفرانت باید آن فرم را ارسال کند؛ باز کردن تنها `redirectUrl` کافی نیست. یاپیکردی کارت را هم روی شروع می‌خواهد (ذخیره نمی‌شود) و IP سرور فروشگاه باید در بانک مجاز باشد.",
            },
          ],
          sections: [
            {
              title: { en: "Providers", fa: "تأمین‌کننده‌ها" },
              items: [
                { en: "**Aggregators:** ZarinPal, Zibal, IDPay, NextPay, Pay.ir, PayPing, plus a generic HTTP gateway.", fa: "**واسط‌ها:** زرین‌پال، زیبال، آیدی‌پی، نکست‌پی، pay.ir، پی‌پینگ، به‌علاوه درگاه HTTP عمومی." },
                { en: "**Banks:** Saman (SEP REST), Bank Mellat (SOAP on bpm.shaparak.ir), Yapi Kredi (Posnet, TRY / USD / EUR / GBP).", fa: "**بانک‌ها:** سامان (REST سپ)، بانک ملت (SOAP روی bpm.shaparak.ir)، یاپیکردی (Posnet، لیر / دلار / یورو / پوند)." },
                { en: "**Installments (Iran):** DigiPay (credit type 11), Snapp Pay, Torob Pay. DigiPay sandbox uses the UAT host. Snapp Pay sandbox uses its public staging host. Torob Pay uses cpg.torobpay.com for both.", fa: "**اقساط ایران:** دیجی‌پی (اعتبار نوع ۱۱)، اسنپ‌پی، ترب‌پی. سندباکس دیجی‌پی هاست UAT است. سندباکس اسنپ‌پی هاست عمومی staging است. ترب‌پی برای هر دو cpg.torobpay.com است." },
                { en: "PayPing bills in toman. An Iranian shop stores Rial, so the rial amount is divided by ten before it is sent. A Rial gateway (ZarinPal and the banks) still receives the rial number.", fa: "پی‌پینگ به تومان صورتحساب می‌دهد. فروشگاه ایرانی ریال ذخیره می‌کند، پس مبلغ ریال قبل از ارسال بر ده تقسیم می‌شود. درگاه ریالی (زرین‌پال و بانک‌ها) همان عدد ریال را می‌گیرد." },
              ],
              callout: {
                tone: "warn",
                text: {
                  en: "An order is marked paid only after the server-to-server verify. The callback query string alone is not enough.",
                  fa: "سفارش فقط بعد از تأیید سرور-به-سرور پرداخت‌شده می‌شود. query string بازگشت به‌تنهایی کافی نیست.",
                },
              },
            },
          ],
          tips: [
            { en: "Leave the callback URL blank to use the shop's own return URL. When you set one, that address is what the bank is given.", fa: "آدرس بازگشت را خالی بگذارید تا آدرس خود فروشگاه استفاده شود. اگر ست کنید، همان به بانک داده می‌شود." },
            { en: "A gateway that already has payments cannot be deleted. Turn it off.", fa: "درگاهی که پرداخت دارد حذف نمی‌شود. آن را خاموش کنید." },
          ],
          related: ["payments", "payments-refunds", "bank-accounts"],
          relatedApi: ["payments"],
        },
        {
          id: "payments-refunds",
          title: { en: "Bank refunds", fa: "استرداد بانکی" },
          adminPath: "/payments/refunds",
          summary: {
            en: "Queue for outgoing bank refunds. Register them here, or start from order detail, then mark completed after the transfer.",
            fa: "صف استرداد خروجی بانکی. همین‌جا ثبت کنید یا از جزئیات سفارش شروع کنید؛ بعد از حواله Mark completed بزنید.",
          },
          purpose: {
            en: "Track offline outgoing bank refunds until Mark completed. New rows can be created on this page (customer + paid payment + company bank + description + receipt).",
            fa: "حواله خروجی آفلاین را تا Mark completed پیگیری کنید. ردیف جدید را همین صفحه بسازید (مشتری + پرداخت Paid + حساب شرکت + توضیحات + فیش).",
          },
          howTo: [
            {
              en: "Use **Register bank refund** on this page: pick customer, the paid payment (order or wallet deposit), company bank account, description, optional receipt. Leave pending for later confirmation, or tick “already sent” to complete now.",
              fa: "روی همین صفحه **ثبت استرداد بانکی** را بزنید: مشتری، پرداخت Paid (سفارش یا واریز کیف پول)، حساب بانکی شرکت، توضیحات، فیش اختیاری. معلق بماند برای تأیید بعدی، یا «حواله ارسال شده» را بزنید تا همان لحظه کامل شود.",
            },
            {
              en: "You can still start refunds from order detail in the **payment currency**: wallet (instant), bank (appears here), or cash/manual (completed immediately).",
              fa: "همچنان می‌توانید از جزئیات سفارش به **ارز پرداخت** استرداد را شروع کنید: کیف پول (فوری)، بانک (این صف)، یا نقدی/دستی (فوری).",
            },
            {
              en: "After goods left stock (posted outbound / shipped), refund auto-creates a warehouse **Return** document. Warehouse sets QC Sellable vs Defective, then Posts to restock (or scrap).",
              fa: "بعد از خروج کالا از انبار (خروج Posted / ارسال‌شده)، استرداد خودکار سند **Return** می‌سازد. انبار QC سالم/معیوب می‌گذارد و با Post موجودی را برمی‌گرداند (یا ضایعات).",
            },
            {
              en: "Attach bank transfer proof directly on each refund row (**Upload scan**) — no need to open the order first.",
              fa: "رسید حواله را مستقیم روی هر ردیف استرداد (**Upload scan**) پیوست کنید — لازم نیست اول سفارش را باز کنید.",
            },
            {
              en: "Process the bank queue; mark completed after the real outgoing transfer.",
              fa: "صف بانکی را انجام دهید؛ بعد از حواله واقعی Mark completed بزنید.",
            },
          ],
          related: ["payments", "orders", "stock-documents", "warehouses"],
        },
        {
          id: "withdrawals",
          title: { en: "Wallet withdrawals", fa: "برداشت کیف پول" },
          adminPath: "/wallets/withdrawals",
          summary: {
            en: "Customer cash-out queue plus admin-registered payouts (money already sent to a customer bank account).",
            fa: "صف برداشت مشتری به‌علاوه ثبت دستی پرداخت به حساب بانکی مشتری (پولی که قبلاً واریز شده).",
          },
          purpose: [
            {
              en: "Clients request withdrawal to a saved bank account; amount is held immediately on the wallet ledger.",
              fa: "مشتری به حساب بانکی ذخیره‌شده درخواست برداشت می‌دهد؛ مبلغ فوراً در دفتر کیف پول hold می‌شود.",
            },
            {
              en: "Finance approves payout or rejects (hold released). Upload the bank receipt scan on the queue row.",
              fa: "مالی پرداخت را تأیید یا رد می‌کند (hold آزاد می‌شود). اسکن رسید بانکی را روی ردیف صف آپلود کنید.",
            },
          ],
          howTo: [
            {
              en: "Use **Register payout** when finance already transferred money: customer, amount, destination bank, description, invoice photo. Debits the wallet immediately and labels the row *Registered by admin*.",
              fa: "وقتی پول از قبل واریز شده **ثبت برداشت** بزنید: مشتری، مبلغ، حساب مقصد، توضیحات، عکس فاکتور. کیف پول فوراً کم می‌شود و ردیف برچسب *ثبت‌شده توسط ادمین* می‌گیرد.",
            },
            {
              en: "Open Withdrawals queue; review amount, client, bank account.",
              fa: "صف Withdrawals را باز کنید؛ مبلغ، مشتری، حساب بانکی را ببینید.",
            },
            {
              en: "Upload payout receipt via **Upload scan** on the row, then approve after real-world payout (or reject with a reason).",
              fa: "رسید پرداخت را با **Upload scan** روی ردیف بگذارید، بعد از پرداخت واقعی تأیید کنید (یا با دلیل رد).",
            },
          ],
          tips: [
            {
              en: "Wallet balance only changes through the ledger Apply API — never expect silent edits.",
              fa: "مانده کیف پول فقط از مسیر دفتر Apply عوض می‌شود — انتظار ویرایش بی‌صدا نداشته باشید.",
            },
          ],
          related: ["clients", "bank-accounts", "wallets", "wallet-detail"],
        },
        {
          id: "wallets",
          title: { en: "Customer wallets", fa: "کیف پول مشتریان" },
          adminPath: "/wallets",
          summary: {
            en: "List of customer wallet balances by currency. Open a row for the ledger (deposits, withdrawals, adjustments).",
            fa: "فهرست مانده کیف پول مشتریان به تفکیک ارز. برای دفتر تراکنش (واریز، برداشت، تعدیل) ردیف را باز کنید.",
          },
          purpose: {
            en: "Find a customer wallet without hunting through the withdrawal queue. Support can also read the same ledger on Support Desk.",
            fa: "بدون گشتن در صف برداشت، کیف پول مشتری را پیدا کنید. پشتیبانی همان دفتر را در میز پشتیبانی هم می‌بیند.",
          },
          howTo: [
            {
              en: "Finance → Customer wallets. Search by name, email, or phone. Open Transaction history.",
              fa: "مالی → کیف پول مشتریان. با نام، ایمیل یا موبایل جستجو کنید. تاریخچه تراکنش را باز کنید.",
            },
            {
              en: "Register incoming money from Payments → Register deposit. Register outgoing money from Withdrawals → Register payout.",
              fa: "ورود پول: Payments → ثبت واریز. خروج پول: Withdrawals → ثبت برداشت.",
            },
          ],
          related: ["withdrawals", "payments", "wallet-detail", "support-desk", "clients"],
        },
        {
          id: "wallet-detail",
          title: { en: "Client wallet detail", fa: "جزئیات کیف پول مشتری" },
          adminPath: "/wallets/client",
          summary: {
            en: "Per-client wallet balance and transaction ledger; admin adjust when permitted.",
            fa: "مانده و دفتر تراکنش per مشتری؛ تعدیل ادمین در صورت مجوز.",
          },
          purpose: {
            en: "Inspect why a balance is what it is; apply manual credit/debit with an audit trail.",
            fa: "ببینید مانده چرا این عدد است؛ بستانکار/بدهکار دستی با ردپای حسابرسی.",
          },
          howTo: [
            {
              en: "Open from client/finance flows; review history before adjusting.",
              fa: "از جریان مشتری/مالی باز کنید؛ قبل از تعدیل تاریخچه را ببینید.",
            },
            {
              en: "Use Adjust Wallet dialog only with a clear business reason recorded.",
              fa: "دیالوگ Adjust Wallet را فقط با دلیل کسب‌وکاری ثبت‌شده استفاده کنید.",
            },
          ],
          related: ["withdrawals", "clients"],
        },
        {
          id: "settlements",
          title: { en: "Settlements", fa: "تسویه‌ها" },
          adminPath: "/finance/settlements",
          summary: {
            en: "Vendor / inter-site / supplier settlements with net, tax and gross amounts.",
            fa: "تسویه فروشنده / بین‌سایتی / تأمین‌کننده با مبالغ خالص، مالیات و ناخالص.",
          },
          purpose: {
            en: "Formalize money owed between parties (marketplace sellers, linked sites, suppliers) including tax lines. Amounts follow the **sale/order currency** (e.g. IRR). Vendors have no separate FX — USD on a settlement is only a reporting mirror, never the payable currency unless the order itself was USD.",
            fa: "رسمی‌کردن پول بین طرف‌ها (فروشنده مارکت‌پلیس، سایت لینک‌شده، تأمین‌کننده) شامل خطوط مالیاتی. مبلغ با **ارز سفارش/فروش** است (مثلاً ریال). وندور ارز جدا ندارد — دلار فقط آینهٔ گزارش است مگر خود سفارش دلار باشد.",
          },
          howTo: [
            {
              en: "Set **Settle in** on the vendor (catalog → Vendors). Null = order/site currency. Linked KRW sites: keep catalog USD; settlement converts sale currency → USD → KRW. Each row stores source cost, USD bridge, dest payable, and rate snapshots. Report: Finance → FX / cost report.",
              fa: "روی وندور **ارز تسویه** را بگذارید. خالی = ارز سفارش. سایت لینک‌شده کرون: کاتالوگ دلار بماند؛ تسویه ریال → دلار → کرون. هر ردیف هزینه مبدأ، پل دلار، مبلغ مقصد و نرخ‌ها را نگه می‌دارد. گزارش: مالی → گزارش تبدیل / هزینه.",
            },
            {
              en: "Open Settlements list → open a settlement detail for counterparty, lines, amounts, actions.",
              fa: "فهرست Settlements → جزئیات یک تسویه برای طرف، خطوط، مبالغ، اقدامات.",
            },
            {
              en: "Finance → Settlement balances groups every linked shop, every seller who defined goods in your warehouse, and every other counterparty. It shows when you last paid them, how much that payment was, and what is still unpaid since then. Settle asks how much of that balance to pay now. Example: you owe shop 1 100,000,000, you pay 80,000,000, and 20,000,000 stays open. The cash posts to accounts payable and the bank. The sale accrual is not posted again. Oldest open documents are closed first.",
              fa: "مالی → مانده تسویه، هر فروشگاه لینک‌شده، هر فروشنده‌ای که کالا را در انبار شما تعریف کرده، و بقیه طرف‌حساب‌ها را یکجا نشان می‌دهد. آخرین تسویه کی بوده و چقدر بوده، و از آن به بعد چقدر مانده است. موقع تسویه می‌گویید از آن مبلغ چقدر همین الان پرداخت شود. مثلاً به فروشگاه ۱ باید ۱۰۰ میلیون بدهید، ۸۰ میلیون می‌دهید و ۲۰ میلیون برای تسویه بعد می‌ماند. فقط همان مبلغ نقد بدهکار حساب‌های پرداختنی و بستانکار بانک می‌شود. تعهد فروش دوباره ثبت نمی‌شود. سندهای باز از قدیمی‌ترین بسته می‌شوند.",
            },
          ],
          related: ["vendors", "suppliers", "tax", "bank-accounts", "settlement-balances"],
        },
        {
          id: "settlement-balances",
          title: { en: "Settlement balances", fa: "مانده تسویه" },
          adminPath: "/finance/settlements/balances",
          summary: {
            en: "What you still owe each linked shop, warehouse seller, or other counterparty, and the last amount you settled.",
            fa: "مانده هر فروشگاه لینک‌شده، فروشنده انبار، یا طرف دیگر، و مبلغ آخرین تسویه.",
          },
          purpose: {
            en: "One row per counterparty and currency. Last settlement is the last cash payment, not each sale document. Outstanding is everything not yet paid. A partial payment leaves the rest for the next time.",
            fa: "برای هر طرف و هر ارز یک ردیف. آخرین تسویه یعنی آخرین پرداخت نقد، نه هر سند فروش. مانده هر چیزی است که هنوز پرداخت نشده. اگر بخشی را بدهید بقیه برای دفعه بعد می‌ماند.",
          },
          howTo: [
            {
              en: "Open Finance → Settlement balances. Read the last date, the last amount, and the outstanding balance.",
              fa: "مالی → مانده تسویه. تاریخ آخرین تسویه، مبلغ آن، و مانده را بخوانید.",
            },
            {
              en: "Choose Settle, type how much of the outstanding balance you are paying, and the bank reference. The line under the amount says what will be paid and what will remain. Paying the whole balance closes it. Example: you owe 100,000,000, you pay 80,000,000, and 20,000,000 stays for the next settlement. A posted warehouse receipt with a supplier adds that receipt to the same outstanding balance.",
              fa: "تسویه را بزنید، بگویید از مانده چقدر را الان می‌دهید، و مرجع بانک را بنویسید. زیر مبلغ نوشته می‌شود چقدر تسویه می‌شود و چقدر می‌ماند. اگر همه مانده را بدهید بسته می‌شود. مثلاً ۱۰۰ میلیون بدهکارید، ۸۰ میلیون می‌دهید و ۲۰ میلیون برای تسویه بعد می‌ماند. رسید انباری که تأمین‌کننده دارد، همان مبلغ را به همین مانده اضافه می‌کند.",
            },
          ],
          related: ["settlements", "vendors", "bank-accounts", "journals"],
        },
        {
          id: "contracts",
          title: { en: "Agency contracts", fa: "قراردادهای آژانس" },
          adminPath: "/finance/contracts",
          summary: {
            en: "Contracts website 1 sells to each client site: build (with optional support), maintenance, hosting, domain, content, SEO, custom work, ads, training, SSL, backup, consulting, or other. Files stay on website 1. Client sites see the bill, payments, and the remainder only.",
            fa: "قراردادهایی که وب‌سایت ۱ برای هر سایت مشتری می‌فروشد: ساخت (با پشتیبانی اختیاری)، نگهداری، هاست، دامنه، محتوا، سئو، توسعه، تبلیغات، آموزش، SSL، پشتیبان، مشاوره یا سایر. فایل‌ها روی وب‌سایت ۱ می‌مانند. سایت مشتری فقط مبلغ، پرداخت و مانده را می‌بیند.",
          },
          purpose: {
            en: "Track what was charged, what the agency paid (for example 12 USD), financing, tax, and profit. Activation posts service income (4500), installment financing (4510), tax payable (2200), and supplier cost (5700) on website 1 and freezes a tax invoice for the tax export. A one-year term allows at most 11 monthly payments. Each installment can add 3% of the principal still unpaid; turn that off and it is not charged. Reminders start one week before a due date, then every other day through that date, and never twice the same day. From one month before the end, website 1 is reminded to set the next price until it is set or a fixed tariff applies. The client hears about the ending only after that price exists, on the same every-other-day pattern. Renewing stops further reminders.",
            fa: "مبلغ گرفته‌شده، هزینهٔ آژانس (مثلاً ۱۲ دلار)، کارمزد اقساط، مالیات و سود ثبت می‌شود. فعال‌سازی درآمد خدمات (۴۵۰۰)، کارمزد اقساط (۴۵۱۰)، مالیات پرداختنی (۲۲۰۰) و هزینه (۵۷۰۰) را در وب‌سایت ۱ می‌نشاند و یک فاکتور مالیاتی برای خروجی اداره مالیات ثابت می‌کند. قرارداد یک‌ساله حداکثر ۱۱ قسط دارد. روی هر قسط می‌توان ۳٪ اصلِ باقی‌مانده اضافه کرد؛ اگر این سود خاموش شود گرفته نمی‌شود. یادآوری از یک هفته قبل از سررسید شروع می‌شود و بعد یک روز در میان تا همان روز می‌رود و در یک روز دو بار نمی‌رود. از یک ماه قبل از پایان، به وب‌سایت ۱ یادآوری می‌شود قیمت بعد را بگذارد تا وقتی ست شود یا تعرفهٔ قطعی داشته باشد. مشتری فقط بعد از مشخص شدن قیمت، با همان فاصلهٔ یک روز در میان، از پایان قرارداد باخبر می‌شود. با تمدید، یادآوری همان قرارداد قطع می‌شود.",
          },
          howTo: [
            {
              en: "Create the website, then you land on New contract. Or open Finance → Contracts, or the description icon on the website list.",
              fa: "سایت را بسازید تا فرم قرارداد باز شود. یا از مالی → قراردادها، یا آیکن روی فهرست وب‌سایت‌ها.",
            },
            {
              en: "Enter the billed amount and currency, the supplier cost, and whether installments add 3% of the remaining principal. Generate the monthly schedule or add principal rows by hand. Save draft, attach the signed files, then Activate. Open Fixed prices for a domain-style tariff.",
              fa: "مبلغ و ارز فروش، هزینهٔ تأمین‌کننده، و اینکه ۳٪ اصل باقی‌مانده روی اقساط بیاید یا نه را وارد کنید. برنامهٔ ماهانه بسازید یا اصل هر قسط را دستی بگذارید. پیش‌نویس را ذخیره کنید، فایل امضاشده را پیوست کنید، سپس فعال کنید. قیمت قطعی مثل دامنه را در قیمت‌های ثابت بگذارید.",
            },
            {
              en: "Record each receipt on the installment. Mark the supplier cost paid when the registrar or host is paid. Waive a remainder only when you will not collect it. Cancelling an unpaid contract reverses the journal.",
              fa: "هر وصول را روی قسط ثبت کنید. وقتی به رجیسترار یا هاست پرداخت شد، هزینهٔ تأمین‌کننده را تسویه‌شده علامت بزنید. بخشش مانده فقط وقتی است که وصول نمی‌کنید. لغو قراردادِ بدون پرداخت، سند را برمی‌گرداند.",
            },
          ],
          related: ["websites", "ledger"],
        },
        {
          id: "payroll",
          title: { en: "Payroll", fa: "حقوق و دستمزد" },
          adminPath: "/hr/payroll",
          summary: {
            en: "Payroll runs, insurance/tax withholdings, printable payslips, Excel export for run / payslips / insurance / tax payable, multi-tier rate brackets.",
            fa: "دوره‌های حقوق، کسر بیمه/مالیات، فیش چاپی، خروجی Excel برای run / فیش / بیمه / مالیات، پله‌های نرخ چندسطحی.",
          },
          howTo: [
            {
              en: "Create a run for a period → Submit → Approve → Mark paid (posts GL). Submit notifies HR/payroll roles (email + WhatsApp when configured).",
              fa: "برای بازه Create run → Submit → Approve → Mark paid (ثبت حسابداری). Submit به نقش‌های HR/حقوق نوتیف می‌دهد.",
            },
            {
              en: "On run detail: **Export Excel**, **Export payslips Excel**, **Print all payslips**, or print one employee payslip. Attach bank payment proof on the run. **Payroll reports** export insurance / tax / statutory as Excel (.xlsx only).",
              fa: "روی جزئیات run: **Export Excel**، **Export payslips Excel**، **Print all payslips** یا فیش یک کارمند. پیوست رسید پرداخت بانکی. **گزارش‌های حقوق** بیمه/مالیات/statutory فقط Excel (.xlsx).",
            },
            {
              en: "Configure progressive brackets under **Rate brackets**. On each contract set **Use flat rates** off to apply brackets (otherwise contract %).",
              fa: "پله‌ها را در **Rate brackets** بگذارید. روی قرارداد **Use flat rates** را خاموش کنید تا پله‌ها اعمال شوند (وگرنه درصد ثابت قرارداد).",
            },
          ],
          related: ["settlements", "bank-accounts", "tax-periods"],
        },
        {
          id: "journals",
          title: { en: "Journals", fa: "دفتر روزنامه" },
          adminPath: "/finance/journals",
          access: {
            en: "accounting.view to read, accounting.post to enter / post / reverse, accounting.report for profit and loss",
            fa: "accounting.view برای دیدن، accounting.post برای ثبت و برگشت، accounting.report برای سود و زیان و تراز",
          },
          summary: {
            en: "The day book. Type income and expenses by hand. Leave Sealed book off and the entry stays out of the tax file. Turn it on and the posted entry is what you export for the tax office.",
            fa: "دفتر روزنامه. درآمد و هزینه را دستی می‌نویسید. دفتر پلمپ خاموش یعنی سند در فایل مالیات نیست. روشن یعنی بعد از ثبت قطعی همان چیزی است که برای اداره مالیات خروجی می‌گیرید.",
          },
          purpose: [
            {
              en: "One ledger, two books. **Internal** is for management (rent or income you are not putting in the tax file). **Sealed book** is the plomb book: posted rows with the switch on are the tax export. Both stay in profit and loss and the trial balance until you turn on **Sealed book only**.",
              fa: "یک دفتر، دو کتاب. **داخلی** برای مدیریت است (اجاره یا درآمدی که در فایل مالیات نمی‌گذارید). **دفتر پلمپ** همان دفتری است که برای مالیات نگه می‌دارید: سطرهای ثبت‌شده با سوئیچ روشن. هر دو در سود و زیان و تراز می‌آیند تا **فقط دفتر پلمپ** را روشن کنید.",
            },
            {
              en: "Orders, payroll, and agency contracts already write their own journals. Do not type those amounts again here or income is doubled. This screen is for money the shop never saw as an order: rent, salary paid outside payroll, a bank fee, cash income with no invoice in the system.",
              fa: "سفارش، حقوق و قرارداد آژانس سند خودشان را می‌سازند. همان مبلغ را اینجا دوباره ننویسید وگرنه درآمد دوبار حساب می‌شود. این صفحه برای پولی است که سفارش نشده: اجاره، حقوقی که خارج از سیستم حقوق داده شده، کارمزد بانک، درآمد نقدی بدون فاکتور داخل سیستم.",
            },
          ],
          howTo: [
            {
              en: "Open a fiscal period first if this year has none: **Finance → Fiscal periods → Generate periods**. A journal date outside an open period cannot be saved. A closed period is report-only.",
              fa: "اگر امسال دوره ندارید اول بسازید: **مالی → دوره‌های مالی → Generate periods**. تاریخی که داخل دوره باز نباشد ذخیره نمی‌شود. دوره بسته فقط برای گزارش است.",
            },
            {
              en: "Standard accounts are created for you. On a journal line, pick the Persian and English name (Cash, Bank, Sales, gateway fees, and the rest). The code is written for you. Add your own code under **Chart of accounts** only when it is not in that list. **Receive**, **Pay**, and **Transfer** fill both lines from those accounts for one amount.",
              fa: "حساب‌های ثابت خودشان ساخته می‌شوند. در سطر سند نام فارسی و انگلیسی را انتخاب کنید (صندوق، بانک، فروش، کارمزد درگاه و بقیه). کد را خود سیستم می‌نویسد. کد تازه را در **سرفصل حساب‌ها** فقط وقتی بسازید که در آن فهرست نیست. **دریافت**، **پرداخت** و **انتقال** هر دو سطر را از همان حساب‌ها با یک مبلغ پر می‌کنند.",
            },
            {
              en: "**Finance → Journals → Journal entry** (needs accounting.post). Set the date, the currency, and the description. **Sealed book** stays off for an internal entry. Turn it on only when this posted entry must be in the tax file.",
              fa: "**مالی → دفتر روزنامه → ثبت سند** (دسترسی accounting.post). تاریخ، ارز و شرح را بگذارید. برای سند داخلی **دفتر پلمپ** خاموش می‌ماند. فقط وقتی این سند ثبت‌شده باید در فایل مالیات باشد آن را روشن کنید.",
            },
            {
              en: "Each line is one account and either a debit or a credit, never both. Add lines until the two totals match and are greater than zero. The totals turn green when they match. **Save draft** keeps it editable. **Post** numbers it into the book (JE-year-month-sequence) and locks it.",
              fa: "هر سطر یک حساب است و یا بدهکار یا بستانکار، نه هر دو. سطر اضافه کنید تا دو جمع برابر و بزرگ‌تر از صفر شوند. وقتی برابرند سبز می‌شوند. **پیش‌نویس** قابل ویرایش می‌ماند. **ثبت قطعی** شماره می‌گیرد (JE-سال‌ماه-ردیف) و قفل می‌شود.",
            },
            {
              en: "Open a draft you typed and use **Edit**. A posted row, and any journal that came from an order, payroll, or a contract, is not edited. Use **Reverse**. The reversal stays in the same book (internal or sealed). Then enter the correct journal if you still need it.",
              fa: "پیش‌نویسی که خودتان زده‌اید را باز کنید و **ویرایش** بزنید. سند ثبت‌شده، و سندی که از سفارش، حقوق یا قرارداد آمده، ویرایش نمی‌شود. **برگشت** بزنید. برگشت در همان کتاب می‌ماند (داخلی یا پلمپ). اگر هنوز لازم است، سند درست را جدا ثبت کنید.",
            },
            {
              en: "On the list, set the dates and the book: **All**, **Sealed book (tax)**, or **Internal**. **Excel** downloads posted lines only; drafts are not in the file. For the tax office, filter Sealed book, then Excel. On the journal itself, attach the scan (invoice or receipt) from the detail page.",
              fa: "در فهرست، تاریخ و کتاب را بگذارید: **همه**، **دفتر پلمپ (مالیات)**، یا **داخلی**. **Excel** فقط سطرهای ثبت‌شده را می‌دهد؛ پیش‌نویس داخل فایل نیست. برای اداره مالیات فیلتر را دفتر پلمپ بگذارید و Excel بگیرید. روی خود سند، از صفحه جزئیات اسکن فاکتور یا رسید را پیوست کنید.",
            },
          ],
          sections: [
            {
              title: { en: "Internal expense — stays out of tax", fa: "هزینه داخلی — داخل مالیات نمی‌رود" },
              body: {
                en: "Use this when you paid a cost and you do not want it in the tax export. Example: office rent of 50,000,000 paid from cash.",
                fa: "وقتی هزینه‌ای داده‌اید و نمی‌خواهید در خروجی مالیات باشد. مثال: اجاره دفتر ۵۰٬۰۰۰٬۰۰۰ از صندوق.",
              },
              items: [
                { en: "Account, once: code `6100`, name Rent, type **Expense**, active.", fa: "یک بار حساب: کد `6100`، نام اجاره، نوع **هزینه**، فعال." },
                { en: "New journal. Date inside the open period. Sealed book **off**.", fa: "سند جدید. تاریخ داخل دوره باز. دفتر پلمپ **خاموش**." },
                { en: "Line 1: `6100` Rent, debit 50,000,000, credit empty.", fa: "سطر ۱: `6100` اجاره، بدهکار ۵۰٬۰۰۰٬۰۰۰، بستانکار خالی." },
                { en: "Line 2: `1100` Cash (or `1200` Bank if it left the bank), debit empty, credit 50,000,000.", fa: "سطر ۲: `1100` صندوق (یا `1200` بانک اگر از بانک رفته)، بدهکار خالی، بستانکار ۵۰٬۰۰۰٬۰۰۰." },
                { en: "Description: rent for the month, internal. Post. The list chip says **Internal**. It is absent from a Sealed-book Excel.", fa: "شرح: اجاره همان ماه، داخلی. ثبت قطعی. چیپ فهرست **داخلی** است. در اکسل دفتر پلمپ نیست." },
              ],
            },
            {
              title: { en: "Internal income — stays out of tax", fa: "درآمد داخلی — داخل مالیات نمی‌رود" },
              body: {
                en: "Cash came in and you are not putting it in the tax file. Do not use `4100` Sales or `4500` Agency contract income; those belong to orders and contracts. Add your own income account.",
                fa: "پول آمده و آن را در فایل مالیات نمی‌گذارید. از `4100` فروش یا `4500` درآمد قرارداد استفاده نکنید؛ آن‌ها مال سفارش و قراردادند. حساب درآمد خودتان را بسازید.",
              },
              items: [
                { en: "Account, once: code `4600`, name Other receipts, type **Income**.", fa: "یک بار حساب: کد `4600`، نام سایر دریافت‌ها، نوع **درآمد**." },
                { en: "Line 1: `1100` Cash (or `1200` Bank), debit the amount.", fa: "سطر ۱: `1100` صندوق (یا `1200` بانک)، بدهکار به مبلغ." },
                { en: "Line 2: `4600`, credit the same amount. Sealed book **off**. Post.", fa: "سطر ۲: `4600`، بستانکار همان مبلغ. دفتر پلمپ **خاموش**. ثبت قطعی." },
              ],
            },
            {
              title: { en: "Sealed expense paid now", fa: "هزینه دفتر پلمپ که همان روز پرداخت شده" },
              body: {
                en: "Same shape as the rent example, but turn **Sealed book** on before you post. That posted journal is included in the tax Excel, and in profit and loss when Sealed book only is on.",
                fa: "همان شکل اجاره، ولی قبل از ثبت قطعی **دفتر پلمپ** را روشن کنید. آن سند ثبت‌شده در اکسل مالیات می‌آید، و در سود و زیان وقتی فقط دفتر پلمپ روشن است.",
              },
              items: [
                { en: "Debit the expense account (`6100` or a new one such as `6200` Salary). Credit `1100` or `1200` for the same amount.", fa: "بدهکار حساب هزینه (`6100` یا یکی مثل `6200` حقوق). بستانکار `1100` یا `1200` به همان مبلغ." },
                { en: "Sealed book **on**. Description should name the month and the supplier. Post, then attach the invoice scan on the detail page.", fa: "دفتر پلمپ **روشن**. شرح، ماه و طرف حساب را بگوید. ثبت قطعی، بعد اسکن فاکتور را در جزئیات سند پیوست کنید." },
              ],
            },
            {
              title: { en: "Sealed expense on credit, then the payment", fa: "هزینه نسیه در دفتر پلمپ، بعد پرداختش" },
              body: {
                en: "Two journals. Both must be sealed, or the tax trial balance will show the expense without the payable, or the payment without the expense.",
                fa: "دو سند. هر دو باید پلمپ باشند، وگرنه تراز مالیاتی هزینه را بدون بدهی نشان می‌دهد، یا پرداخت را بدون هزینه.",
              },
              items: [
                { en: "On the invoice date: debit the expense, credit `2100` Accounts payable. Sealed book **on**. Post.", fa: "در تاریخ فاکتور: بدهکار هزینه، بستانکار `2100` حساب‌های پرداختنی. دفتر پلمپ **روشن**. ثبت قطعی." },
                { en: "On the day you pay: debit `2100`, credit `1100` or `1200`, same amount. Sealed book **on**. Post.", fa: "روزی که پرداخت می‌کنید: بدهکار `2100`، بستانکار `1100` یا `1200`، همان مبلغ. دفتر پلمپ **روشن**. ثبت قطعی." },
              ],
            },
            {
              title: { en: "Sealed income you will file", fa: "درآمدی که در دفتر پلمپ می‌ماند" },
              body: {
                en: "Money you will show to the tax office and that did not already become an order or a contract. If it is an order, record the order instead. If it is an agency contract, activate the contract instead.",
                fa: "پولی که به اداره مالیات نشان می‌دهید و از قبل سفارش یا قرارداد نشده. اگر سفارش است، سفارش را ثبت کنید. اگر قرارداد آژانس است، قرارداد را فعال کنید.",
              },
              items: [
                { en: "Debit `1100` or `1200` when the cash arrives, or debit `1300` Accounts receivable if they will pay later.", fa: "اگر پول آمده بدهکار `1100` یا `1200`. اگر بعداً می‌دهند بدهکار `1300` حساب‌های دریافتنی." },
                { en: "Credit an income account you added (or `4400` Other income). Sealed book **on**. Post.", fa: "بستانکار حساب درآمدی که ساخته‌اید (یا `4400` سایر درآمدها). دفتر پلمپ **روشن**. ثبت قطعی." },
                { en: "When a receivable is collected later: debit cash or bank, credit `1300`, sealed **on**. Do not credit income again.", fa: "وقتی طلب بعداً وصول شد: بدهکار صندوق یا بانک، بستانکار `1300`، پلمپ **روشن**. درآمد را دوباره بستانکار نکنید." },
              ],
            },
            {
              title: { en: "What to hand the tax office", fa: "چه چیزی را برای اداره مالیات برمی‌دارید" },
              items: [
                { en: "**Journals**, dates of the filing period, book = Sealed book, then **Excel**. Columns are entry, date, account, debit, credit, description, and ReportToTax. Only posted lines. Reversed rows stay in the file together with their reversal, so the pair nets to zero.", fa: "**دفتر روزنامه**، تاریخ دوره اظهار، کتاب = دفتر پلمپ، بعد **Excel**. ستون‌ها: شماره، تاریخ، حساب، بدهکار، بستانکار، شرح، و ReportToTax. فقط سطر ثبت‌شده. سند برگشت‌خورده همراه برگشتش در فایل می‌ماند تا جمع جفت صفر شود." },
                { en: "**Finance → Profit & loss** and **Finance → Trial balance**, same dates, **Sealed book only** on, then Excel. With that switch off, internal journals are included on purpose.", fa: "**مالی → سود و زیان** و **مالی → تراز آزمایشی**، همان تاریخ‌ها، **فقط دفتر پلمپ** روشن، بعد Excel. اگر آن سوئیچ خاموش باشد، سند داخلی عمداً داخل گزارش است." },
                { en: "VAT filing windows under **Sales → Tax periods** are a separate snapshot of invoices. They do not replace this day book.", fa: "دوره‌های اظهار مالیات بر ارزش افزوده در **فروش → دوره‌های مالیاتی** اسنپ‌شات فاکتورهاست و جای این دفتر روزنامه را نمی‌گیرد." },
              ],
              callout: {
                tone: "warn",
                text: {
                  en: "Posting needs an open fiscal period on that date. If you see “No fiscal period covers this date” or “Fiscal period is closed”, generate or reopen the period, then post. A failed post after a successful save leaves the draft; open it from the list and post again.",
                  fa: "ثبت قطعی به دوره مالی باز در همان تاریخ نیاز دارد. اگر «No fiscal period covers this date» یا «Fiscal period is closed» دیدید، دوره را بسازید یا باز کنید و بعد ثبت کنید. اگر ذخیره شده ولی ثبت قطعی خطا داده، پیش‌نویس مانده؛ از فهرست بازش کنید و دوباره ثبت قطعی بزنید.",
                },
              },
            },
          ],
          tips: [
            {
              en: "The number is assigned when the draft is saved, not only when you post. A line with an amount and no account is rejected. Debit and credit on the same line are rejected.",
              fa: "شماره هنگام ذخیره پیش‌نویس می‌آید، نه فقط موقع ثبت قطعی. سطر با مبلغ و بدون حساب رد می‌شود. بدهکار و بستانکار روی یک سطر رد می‌شود.",
            },
            {
              en: "Website 1’s master user picks the website on the list; the new-entry button follows that website. A client admin only writes the site they are signed into.",
              fa: "کاربر مستر وب‌سایت ۱ سایت را بالای فهرست انتخاب می‌کند و دکمه سند جدید همان سایت را باز می‌کند. ادمین سایت مشتری فقط سایت خودش را می‌نویسد.",
            },
            {
              en: "Deactivating an account hides it from new lines. Journals already posted on it stay in the reports.",
              fa: "غیرفعال کردن حساب آن را از سطرهای جدید برمی‌دارد. سندی که قبلاً با آن ثبت شده در گزارش می‌ماند.",
            },
          ],
          related: ["chart-of-accounts", "fiscal-periods", "profit-and-loss", "trial-balance", "balance-sheet", "product-profit", "contracts", "ledger"],
          keywords: [
            { en: "journal day book sealed tax internal manual expense income", fa: "دفتر روزنامه پلمپ مالیات داخلی هزینه درآمد سند" },
          ],
        },
        {
          id: "balance-sheet",
          title: { en: "Balance sheet", fa: "ترازنامه" },
          adminPath: "/finance/reports/balance-sheet",
          access: { en: "accounting.report", fa: "accounting.report" },
          summary: {
            en: "Assets, liabilities, and equity through a date, plus earnings that are not yet closed into retained earnings. Amounts are in the website currency. A journal in another currency is left out when that currency has no rate.",
            fa: "دارایی، بدهی و سرمایه تا یک تاریخ، به‌اضافه سودی که هنوز به سود انباشته بسته نشده. مبلغ‌ها به ارز سایت است. سندی که ارزش نرخ ندارد در جمع نمی‌آید.",
          },
          howTo: [
            { en: "Open **Finance → Balance sheet**, pick the date, and run. **Sealed book only** keeps internal journals out.", fa: "**مالی → ترازنامه** را باز کنید، تاریخ را بگذارید و اجرا کنید. **فقط دفتر پلمپ** سند داخلی را بیرون می‌گذارد." },
          ],
          related: ["journals", "profit-and-loss", "trial-balance", "fiscal-periods"],
        },
        {
          id: "product-profit",
          title: { en: "Product profit", fa: "سود هر کالا" },
          adminPath: "/finance/reports/product-profit",
          access: { en: "accounting.report", fa: "accounting.report" },
          summary: {
            en: "Per paid order line: sales, discount, purchase or make cost, allocated shipping, merchant gateway fee, VAT, product profit, and what is left after tax. The same totals group by day, week, or month, with order count and unit count.",
            fa: "برای هر سطر سفارش پرداخت‌شده: فروش، تخفیف، بهای خرید یا ساخت، سهم پست، کارمزد درگاه که فروشنده داده، ارزش افزوده، سود کالا، و مبلغ باقی‌مانده بعد از مالیات. همان جمع را روز، هفته یا ماه می‌بینید، با تعداد سفارش و تعداد کالا.",
          },
          howTo: [
            { en: "Open **Finance → Product profit**. Choose each product, or by day, week, or month. Excel follows the view you are looking at. Cancelled and refunded orders are not in this report; those stay on the journal.", fa: "**مالی → سود هر کالا**. هر کالا، یا روز، هفته، یا ماه. اکسل همان نمایی است که می‌بینید. سفارش لغوشده و مسترد در این گزارش نیست؛ آن‌ها روی دفتر می‌مانند." },
            { en: "Profit is net sales minus cost, shipping, and the gateway fee. VAT is a separate column. When the price already includes VAT, left-after-tax does not subtract VAT again.", fa: "سود یعنی فروش خالص منهای بهای تمام‌شده، پست و کارمزد درگاه. ارزش افزوده ستون جداست. اگر قیمت از قبل با مالیات بوده، مبلغ باقی‌مانده مالیات را دوباره کم نمی‌کند." },
          ],
          related: ["journals", "orders", "payment-gateways", "profit-and-loss"],
        },
        {
          id: "chart-of-accounts",
          title: { en: "Chart of accounts", fa: "سرفصل حساب‌ها" },
          adminPath: "/finance/coa",
          access: {
            en: "accounting.view to read, accounting.post to add or rename",
            fa: "accounting.view برای دیدن، accounting.post برای ساختن و تغییر نام",
          },
          summary: {
            en: "The accounts you pick on a journal line. Seeded accounts already exist. Add your own for rent, salary, and other income.",
            fa: "حساب‌هایی که در سطر سند انتخاب می‌کنید. حساب‌های آماده از قبل هستند. اجاره، حقوق و سایر درآمد را خودتان اضافه می‌کنید.",
          },
          purpose: [
            {
              en: "A new account is not a system account: you choose the code, the name, and the type. A system account (marked *) can be renamed or switched off, not deleted and not given a new code. Profit and loss reads **Income** and **Expense** only. Cash, bank, receivables, and payables are **Asset** or **Liability**, so they show on the trial balance and not as profit.",
              fa: "حساب جدید سیستمی نیست: کد، نام و نوع را خودتان می‌گذارید. حساب سیستمی (علامت *) را می‌توان تغییر نام داد یا خاموش کرد، نه حذف و نه کد جدید. سود و زیان فقط **درآمد** و **هزینه** را می‌خواند. صندوق، بانک، دریافتنی و پرداختنی **دارایی** یا **بدهی** هستند و در تراز می‌آیند، نه در سود.",
            },
          ],
          howTo: [
            {
              en: "**Finance → Chart of accounts**. Code up to 20 characters, name up to 200, type, Active on, Save. Click a row to load it back into the form.",
              fa: "**مالی → سرفصل حساب‌ها**. کد تا ۲۰ نویسه، نام تا ۲۰۰، نوع، فعال روشن، ذخیره. روی ردیف بزنید تا در فرم بیاید.",
            },
            {
              en: "Suggested codes that do not collide with the seeded list: `6100` rent, `6200` salary outside payroll, `6300` bank fees, `4600` income you type by hand. Leave `4100`, `4500`, `4510`, `5100`, and `5700` for the system.",
              fa: "کدهای پیشنهادی که با فهرست آماده تداخل ندارند: `6100` اجاره، `6200` حقوق خارج از سیستم حقوق، `6300` کارمزد بانک، `4600` درآمد دستی. `4100`، `4500`، `4510`، `5100` و `5700` را برای سیستم بگذارید.",
            },
          ],
          sections: [
            {
              title: { en: "Accounts already on every website", fa: "حساب‌هایی که روی هر سایت از قبل هست" },
              definitions: [
                { term: { en: "1100 / 1200", fa: "1100 / 1200" }, def: { en: "Cash and Bank. Credit these when money leaves; debit them when money arrives.", fa: "صندوق و بانک. وقتی پول می‌رود بستانکار، وقتی پول می‌آید بدهکار." } },
                { term: { en: "1300 / 2100", fa: "1300 / 2100" }, def: { en: "Accounts receivable and Accounts payable. Use them when the invoice and the cash are on different days.", fa: "دریافتنی و پرداختنی. وقتی فاکتور و پول در دو روز است." } },
                { term: { en: "2200", fa: "2200" }, def: { en: "Tax payable. Orders and contracts post tax here. Do not retype that tax by hand.", fa: "مالیات پرداختنی. سفارش و قرارداد مالیات را اینجا می‌نشانند. همان مالیات را دستی دوباره ننویسید." } },
                { term: { en: "4100, 4200, 4300, 4400", fa: "4100، 4200، 4300، 4400" }, def: { en: "Sales, shipping income, markup, other income. `4400` is the safe seeded account for sealed or internal income you type yourself.", fa: "فروش، درآمد ارسال، روکشی، سایر درآمد. `4400` حساب آماده امن برای درآمدی است که خودتان می‌نویسید، چه پلمپ چه داخلی." } },
                { term: { en: "4500 / 4510 / 5700", fa: "4500 / 4510 / 5700" }, def: { en: "Agency contract income, installment financing, and agency contract cost. Written when a contract is activated.", fa: "درآمد قرارداد، کارمزد اقساط، و هزینه قرارداد. با فعال شدن قرارداد نوشته می‌شوند." } },
                { term: { en: "5100–5600", fa: "5100 تا 5600" }, def: { en: "Cost of goods, payroll, employer insurance, refunds, vendor settlements, operating expenses. `5600` can take a sealed operating cost if you do not want a new code.", fa: "بهای تمام‌شده، حقوق، بیمه کارفرما، تخفیف و استرداد، تسویه فروشنده، هزینه‌های عملیاتی. اگر کد جدید نمی‌خواهید یک هزینه عملیاتی پلمپ را می‌توانید روی `5600` بگذارید." } },
              ],
            },
          ],
          tips: [
            {
              en: "The code must be unique on that website. Turning Active off hides the account on the journal form. Journals already posted keep it.",
              fa: "کد در همان سایت یکتا است. خاموش کردن فعال، حساب را از فرم سند برمی‌دارد. سندهایی که قبلاً ثبت شده‌اند همان حساب را نگه می‌دارند.",
            },
          ],
          related: ["journals", "fiscal-periods", "profit-and-loss"],
          keywords: [
            { en: "chart account rent salary expense income", fa: "سرفصل حساب اجاره حقوق هزینه درآمد" },
          ],
        },
        {
          id: "profit-and-loss",
          title: { en: "Profit and loss", fa: "سود و زیان" },
          adminPath: "/finance/reports/pnl",
          access: { en: "accounting.report", fa: "accounting.report" },
          summary: {
            en: "Income minus expenses from posted journals. Internal entries are included until Sealed book only is on.",
            fa: "درآمد منهای هزینه از سندهای ثبت‌شده. سند داخلی هم هست تا فقط دفتر پلمپ را روشن کنید.",
          },
          purpose: {
            en: "Use the switch off for the management result (internal plus sealed). Turn **Sealed book only** on for the figure that matches the tax-file journals. Drafts are ignored. Reversed journals drop out.",
            fa: "سوئیچ خاموش یعنی نتیجه مدیریتی (داخلی به‌علاوه پلمپ). **فقط دفتر پلمپ** روشن یعنی عددی که با سندهای فایل مالیات می‌خواند. پیش‌نویس نادیده گرفته می‌شود. سند برگشت‌خورده کنار می‌رود.",
          },
          howTo: [
            {
              en: "**Finance → Profit & loss**. Set the dates, run, then Excel. The file has income rows, expense rows, and net profit.",
              fa: "**مالی → سود و زیان**. تاریخ را بگذارید، اجرا کنید، بعد Excel. فایل ردیف درآمد، ردیف هزینه و سود خالص دارد.",
            },
          ],
          related: ["journals", "trial-balance", "chart-of-accounts"],
        },
        {
          id: "trial-balance",
          title: { en: "Trial balance", fa: "تراز آزمایشی" },
          adminPath: "/finance/reports/trial-balance",
          access: { en: "accounting.report", fa: "accounting.report" },
          summary: {
            en: "Debit and credit totals by account from posted journals. The same Sealed book only switch as profit and loss.",
            fa: "جمع بدهکار و بستانکار هر حساب از سندهای ثبت‌شده. همان سوئیچ فقط دفتر پلمپ که در سود و زیان است.",
          },
          howTo: [
            {
              en: "**Finance → Trial balance**. For the tax office, turn **Sealed book only** on, use the filing dates, and export Excel. With the switch off you see internal cash and expenses too.",
              fa: "**مالی → تراز آزمایشی**. برای اداره مالیات **فقط دفتر پلمپ** را روشن کنید، تاریخ اظهار را بگذارید و Excel بگیرید. سوئیچ خاموش یعنی صندوق و هزینه داخلی را هم می‌بینید.",
            },
          ],
          related: ["journals", "profit-and-loss", "fiscal-periods"],
        },
        {
          id: "fiscal-periods",
          title: { en: "Fiscal periods", fa: "دوره‌های مالی / حسابرسی" },
          adminPath: "/finance/periods",
          summary: {
            en: "Site owner sets day/week/month/year calendar and close due dates. Closing carries balance-sheet opening balances into the next period; closed periods are report-only.",
            fa: "صاحب سایت تقویم روز/هفته/ماه/سال و سررسید بستن را تعیین می‌کند. با بستن، مانده ترازنامه به دوره بعد می‌رود؛ دوره‌های بسته فقط در گزارش دیده می‌شوند.",
          },
          howTo: [
            {
              en: "Save calendar settings → Generate periods for a year → Close & carry balances on the earliest open period when due.",
              fa: "تنظیمات تقویم را ذخیره کنید → Generate periods → وقتی سررسید شد Close & carry balances روی قدیمی‌ترین دوره باز.",
            },
            {
              en: "Journals only post into open periods. Toggle Show closed to review history and open trial balance for that range.",
              fa: "سند حسابداری فقط در دوره باز ثبت می‌شود. Show closed برای تاریخچه و Trial balance همان بازه.",
            },
          ],
          related: ["journals", "tax-periods", "settlements"],
        },
        {
          id: "tax-periods",
          title: { en: "Tax periods", fa: "دوره‌های مالیاتی" },
          adminPath: "/sales/tax/periods",
          summary: {
            en: "Persisted filing windows with VAT snapshots (output + settlement). Attach authority letters. Separate from live VAT report and GL fiscal periods.",
            fa: "بازه‌های اظهارنامه با اسنپ‌شات VAT (خروجی + تسویه). پیوست نامه سازمان. جدا از گزارش زنده VAT و دوره حسابداری.",
          },
          howTo: [
            {
              en: "Create period with code + dates → Generate snapshot or Close (auto-snapshots) → Mark filed. Upload scans on the period detail.",
              fa: "دوره با کد و تاریخ بسازید → Generate snapshot یا Close → Mark filed. اسکن‌ها را روی جزئیات دوره آپلود کنید.",
            },
          ],
          related: ["payroll", "settlements"],
        },
        {
          id: "bank-accounts",
          title: { en: "Bank accounts", fa: "حساب‌های بانکی" },
          adminPath: "/finance/bank-accounts",
          summary: {
            en: "Organization/website bank accounts used for payouts, receipts, and display to customers.",
            fa: "حساب‌های بانکی سازمان/وب‌سایت برای پرداخت، دریافت و نمایش به مشتری.",
          },
          purpose: {
            en: "Master list of accounts linked to banks; needed for manual payment instructions and finance ops.",
            fa: "فهرست اصلی حساب‌های متصل به بانک؛ لازم برای دستور پرداخت دستی و عملیات مالی.",
          },
          howTo: [
            {
              en: "Ensure Banks exist (super admin) → create Bank Accounts with IBAN/account fields.",
              fa: "ابتدا Banks (سوپرادمین) → سپس Bank Accounts با فیلدهای شبا/حساب.",
            },
          ],
          related: ["banks", "payments", "withdrawals"],
        },
        {
          id: "currency-rates",
          title: { en: "Exchange rates", fa: "نرخ ارز" },
          adminPath: "/finance/currency-rates",
          summary: {
            en: "How many units of each currency equal 1 USD; multi-currency mode toggle per site.",
            fa: "چند واحد از هر ارز برابر ۱ USD است؛ سوییچ حالت چندارزی per سایت.",
          },
          purpose: [
            {
              en: "Catalog prices stay in site currency; USD dual storage enables conversion for other storefront currencies.",
              fa: "قیمت کاتالوگ در ارز سایت می‌ماند؛ ذخیره دوگانه USD تبدیل برای ارزهای دیگر استورفرانت را ممکن می‌کند.",
            },
            {
              en: "Single-currency sites still set the default rate for the site currency.",
              fa: "سایت‌های تک‌ارزی هم نرخ پیش‌فرض ارز سایت را تنظیم می‌کنند.",
            },
          ],
          howTo: [
            {
              en: "Open Exchange Rates; set units-per-1-USD (e.g. IRR ≈ 2,000,000).",
              fa: "Exchange Rates را باز کنید؛ واحد per ۱ USD را بگذارید (مثلاً IRR ≈ ۲٬۰۰۰٬۰۰۰).",
            },
            {
              en: "Enable multi-currency only if you truly need extra display currencies and dual USD storage.",
              fa: "multi-currency را فقط اگر واقعاً ارز نمایشی اضافه و ذخیره USD لازم دارید روشن کنید.",
            },
          ],
          related: ["currencies", "products", "orders"],
        },
        {
          id: "banks",
          title: { en: "Banks", fa: "بانک‌ها" },
          adminPath: "/finance/banks",
          summary: {
            en: "Global bank directory (super admin) referenced by bank accounts.",
            fa: "فهرست سراسری بانک‌ها (سوپرادمین) مرجع حساب‌های بانکی.",
          },
          access: { en: "Super admin / master only", fa: "فقط سوپرادمین / مستر" },
          purpose: {
            en: "Canonical bank names/codes so accounts are consistent across websites.",
            fa: "نام/کد استاندارد بانک تا حساب‌ها بین وب‌سایت‌ها یکدست باشند.",
          },
          howTo: [
            {
              en: "Maintain the bank list; then site finance users attach accounts to these banks.",
              fa: "فهرست بانک را نگه دارید؛ بعد کاربران مالی سایت حساب را به این بانک‌ها وصل می‌کنند.",
            },
          ],
          related: ["bank-accounts"],
        },
        {
          id: "currencies",
          title: { en: "Currencies", fa: "ارزها" },
          adminPath: "/finance/currencies",
          summary: {
            en: "Global currency catalog (super admin): codes, precision, display.",
            fa: "کاتالوگ سراسری ارز (سوپرادمین): کد، دقت، نمایش.",
          },
          access: { en: "Super admin / master only", fa: "فقط سوپرادمین / مستر" },
          purpose: {
            en: "Define which currency codes exist in the system before sites use them in rates/pricing.",
            fa: "تعریف کدهای ارز موجود در سیستم قبل از استفاده سایت‌ها در نرخ/قیمت.",
          },
          howTo: [
            {
              en: "Add/edit currencies carefully — changing precision later is painful for historical orders.",
              fa: "ارز را با دقت اضافه/ویرایش کنید — عوض کردن precision بعداً برای سفارش‌های تاریخی سخت است.",
            },
          ],
          related: ["currency-rates"],
        },
      ],
    },

    /* ───────────────────── Promotions & shipping ───────────────────── */
    {
      id: "promotions",
      title: { en: "Promotions & shipping", fa: "پروموشن و ارسال" },
      summary: {
        en: "Coupons, shipping methods/rates, tax rates, VAT report.",
        fa: "کوپن، روش/نرخ ارسال، نرخ مالیات، گزارش VAT.",
      },
      pages: [
        {
          id: "coupons",
          title: { en: "Coupons", fa: "کوپن‌ها" },
          adminPath: "/sales/coupons",
          summary: {
            en: "Discount codes and promotional rules applied at checkout.",
            fa: "کد تخفیف و قوانین پروموشن در تسویه حساب.",
          },
          purpose: {
            en: "Drive campaigns with percentage/fixed discounts, limits, validity windows.",
            fa: "کمپین با تخفیف درصدی/مبلغی، سقف، بازه اعتبار.",
          },
          howTo: [
            {
              en: "Create a coupon with code, discount type/value, constraints, active dates. Min order 0 means no minimum; when set, cart must exceed it.",
              fa: "کوپن با کد، نوع/مقدار تخفیف، محدودیت‌ها، تاریخ فعال بسازید. حداقل سفارش 0 یعنی بدون حداقل؛ اگر مقدار داشت سبد باید بیشتر باشد.",
            },
            {
              en: "Amounts are in site currency (no dollar sign). Test on storefront checkout before announcing publicly.",
              fa: "مبالغ به ارز سایت است (بدون علامت دلار). قبل از اعلام عمومی روی تسویه استورفرانت تست کنید.",
            },
          ],
          related: ["orders"],
        },
        {
          id: "shipping",
          title: { en: "Shipping", fa: "ارسال" },
          adminPath: "/sales/shipping",
          summary: {
            en: "Shipping methods (post, motorcycle, …), prepaid/COD modes, free-shipping thresholds, and rate tables.",
            fa: "روش‌های ارسال (پست، پیک، …)، حالت پیش‌پرداخت/COD، آستانه ارسال رایگان و جدول نرخ.",
          },
          purpose: {
            en: "Tell checkout how orders can be delivered, what they cost, and when shipping is free.",
            fa: "به تسویه بگوید سفارش چطور ارسال می‌شود، چقدر هزینه دارد و کی رایگان است.",
          },
          howTo: [
            {
              en: "Define methods with prepaid and/or COD, optional free-shipping min order, then attach zone rates.",
              fa: "روش‌ها را با prepaid و/یا COD و حداقل سفارش برای ارسال رایگان تعریف کنید، سپس نرخ منطقه‌ای وصل کنید.",
            },
            {
              en: "Site-wide COD and free-shipping floors are also on Website edit (Shipping & delivery).",
              fa: "سوییچ COD و آستانه ارسال رایگان سراسری در ویرایش وب‌سایت (Shipping & delivery) هم هست.",
            },
            {
              en: "Validate with sample carts for different destinations and cart totals.",
              fa: "با سبد نمونه برای مقصدها و مبالغ مختلف اعتبارسنجی کنید.",
            },
          ],
          related: ["orders", "tax", "initial-countries", "websites"],
        },
        {
          id: "tax",
          title: { en: "Tax rates", fa: "نرخ مالیات" },
          adminPath: "/sales/tax",
          summary: {
            en: "Tax/VAT rate configuration applied to sellable amounts.",
            fa: "پیکربندی نرخ مالیات/VAT اعمال‌شده روی مبالغ فروش.",
          },
          purpose: {
            en: "Compliance and correct invoice totals for jurisdictions you sell in.",
            fa: "انطباق و جمع صحیح فاکتور برای حوزه‌هایی که می‌فروشید.",
          },
          howTo: [
            {
              en: "Create tax rates with the correct percentage and scope.",
              fa: "نرخ مالیات با درصد و محدوده درست بسازید.",
            },
            {
              en: "Confirm product/order totals include or exclude tax per your pricing policy.",
              fa: "تأیید کنید جمع محصول/سفارش مطابق سیاست قیمت‌گذاری tax-inclusive یا exclusive است.",
            },
          ],
          related: ["vat-report", "orders", "settlements"],
        },
        {
          id: "vat-report",
          title: { en: "VAT report", fa: "گزارش VAT" },
          adminPath: "/sales/tax/report",
          summary: {
            en: "Reporting view over VAT/tax collected for finance/compliance.",
            fa: "نمای گزارش مالیات/VAT جمع‌شده برای مالی/انطباق.",
          },
          purpose: {
            en: "Summarize taxable sales for a period without exporting the whole order database manually.",
            fa: "خلاصه فروش مشمول برای یک بازه بدون خروجی دستی کل دیتابیس سفارش.",
          },
          howTo: [
            {
              en: "Open VAT report, set period, run the report, then use Print PDF to print the rendered report HTML (not the full admin chrome).",
              fa: "گزارش VAT را باز کنید، بازه بگذارید، اجرا کنید، سپس Print PDF تا HTML رندر‌شده گزارش چاپ/PDF شود (نه کل پنل ادمین).",
            },
          ],
          related: ["tax", "orders", "settlements"],
        },
      ],
    },

    /* ───────────────────── Messages ───────────────────── */
    {
      id: "messages",
      title: { en: "Messages", fa: "پیام‌ها" },
      summary: {
        en: "Send messages on any channel, the send log, contact inbox, SMTP accounts, email templates, SMS and WhatsApp gateways.",
        fa: "ارسال پیام در هر کانال، گزارش ارسال، صندوق تماس، حساب SMTP، قالب ایمیل، درگاه‌های پیامک و واتس‌اپ.",
      },
      pages: [
        {
          id: "send-message",
          title: { en: "Send message", fa: "ارسال پیام" },
          adminPath: "/messages/send",
          summary: {
            en: "Send one email, SMS, WhatsApp or in-app message to staff, customers or any address.",
            fa: "ارسال یک ایمیل، پیامک، واتس‌اپ یا پیام درون‌سیستمی به کارکنان، مشتریان یا هر نشانی دلخواه.",
          },
          purpose: {
            en: "Reach anyone from the panel without leaving it: a notice to all customers, a reminder to one staff member, or a text to a number that is not in the system. Requires the **messages.send** permission.",
            fa: "رساندن پیام به هر کسی بدون خروج از پنل: اطلاعیه به همه مشتریان، یادآوری به یک کارمند، یا پیامک به شماره‌ای که در سیستم نیست. نیازمند دسترسی **messages.send**.",
          },
          howTo: [
            {
              en: "Pick the channel. A channel with no working account/gateway is highlighted and links to the page that sets it up.",
              fa: "کانال را انتخاب کنید. کانالی که حساب/درگاه فعال ندارد مشخص می‌شود و به صفحه تنظیم آن لینک می‌دهد.",
            },
            {
              en: "Add recipients: search staff and customers by name, email or mobile; type other addresses one per line (numbers starting with + keep their own country code); or tick **All active staff members** / **All active customers**.",
              fa: "گیرندگان را اضافه کنید: کارکنان و مشتریان را با نام، ایمیل یا موبایل جستجو کنید؛ نشانی‌های دیگر را هر کدام در یک خط بنویسید (شماره‌هایی که با + شروع می‌شوند کد کشور خودشان را نگه می‌دارند)؛ یا **همه کارکنان فعال** / **همه مشتریان فعال** را انتخاب کنید.",
            },
            {
              en: "Write the text. `{name}` is replaced with each recipient's name. For SMS the counter shows how many parts the message will cost.",
              fa: "متن را بنویسید. `{name}` با نام هر گیرنده جایگزین می‌شود. برای پیامک، شمارنده تعداد بخش‌های پیامک را نشان می‌دهد.",
            },
            {
              en: "Press **Send** and confirm. The result shows how many were sent, failed, or skipped because the person has no address for that channel.",
              fa: "**ارسال** را بزنید و تأیید کنید. نتیجه تعداد ارسال‌شده، ناموفق، و ردشده (به‌دلیل نداشتن نشانی برای آن کانال) را نشان می‌دهد.",
            },
          ],
          tips: [
            {
              en: "**In-app** messages land in the recipient's admin-panel Inbox, so they only reach staff members — customers and typed-in addresses are skipped.",
              fa: "پیام **درون‌سیستمی** به صندوق پیام پنل مدیریت گیرنده می‌رسد، پس فقط به کارکنان ارسال می‌شود — مشتریان و نشانی‌های تایپ‌شده رد می‌شوند.",
            },
            {
              en: "Each person gets one message even if picked twice or also included in \"All customers\".",
              fa: "هر نفر فقط یک پیام دریافت می‌کند، حتی اگر دو بار انتخاب شده یا در «همه مشتریان» هم باشد.",
            },
          ],
          related: ["message-log", "email-accounts", "sms-gateways", "whatsapp-gateways"],
        },
        {
          id: "message-log",
          title: { en: "Send log", fa: "گزارش ارسال پیام" },
          adminPath: "/messages/log",
          summary: {
            en: "Every outgoing email, SMS, WhatsApp and in-app message: what, to whom, when, how, and the outcome.",
            fa: "همه ایمیل‌ها، پیامک‌ها، پیام‌های واتس‌اپ و درون‌سیستمی ارسالی: چه چیزی، برای چه کسی، چه زمانی، از چه راهی و با چه نتیجه‌ای.",
          },
          purpose: {
            en: "Answer \"did the customer get it?\" — the log records messages sent by hand **and** automatic ones (order shipped, admin notifications, verification codes, gateway tests). Requires **messages.log**.",
            fa: "پاسخ به «آیا به مشتری رسید؟» — گزارش هم پیام‌های دستی **و** هم خودکار (ارسال سفارش، اعلان‌های مدیریت، کدهای تأیید، تست درگاه) را ثبت می‌کند. نیازمند **messages.log**.",
          },
          howTo: [
            {
              en: "Filter by channel, status, source, date range, recipient, text or sender. The chips above the grid total the current filter.",
              fa: "بر اساس کانال، وضعیت، منبع، بازه تاریخ، گیرنده، متن یا فرستنده فیلتر کنید. برچسب‌های بالای جدول جمع فیلتر فعلی را نشان می‌دهند.",
            },
            {
              en: "Click a row for the full text, the gateway/account used and — for a failure — the gateway's error.",
              fa: "روی هر ردیف کلیک کنید تا متن کامل، درگاه/حساب استفاده‌شده و — در صورت خطا — پیام خطای درگاه را ببینید.",
            },
          ],
          tips: [
            {
              en: "**Sent** means the gateway or mail server accepted the message; it is not a delivery receipt from the handset or mailbox.",
              fa: "**ارسال‌شده** یعنی درگاه یا سرور ایمیل پیام را پذیرفته است؛ رسید تحویل از گوشی یا صندوق ایمیل نیست.",
            },
            {
              en: "Verification codes and password-reset links are recorded **without their text**, so nobody with log access can use them.",
              fa: "کدهای تأیید و لینک‌های بازیابی رمز **بدون متن** ثبت می‌شوند تا کسی که به گزارش دسترسی دارد نتواند از آن‌ها استفاده کند.",
            },
            {
              en: "Holders of **messages.delete** can clear entries older than 30 days – 1 year from the ⋮ menu.",
              fa: "دارندگان **messages.delete** می‌توانند از منوی ⋮ ردیف‌های قدیمی‌تر از ۳۰ روز تا ۱ سال را پاک کنند.",
            },
          ],
          related: ["send-message", "sms-gateways", "whatsapp-gateways", "email-accounts"],
        },
        {
          id: "contact-messages",
          title: { en: "Contact messages", fa: "پیام‌های تماس" },
          adminPath: "/messages/contacts",
          summary: {
            en: "Messages submitted via contact forms on the public site.",
            fa: "پیام‌های ارسال‌شده از فرم تماس سایت عمومی.",
          },
          purpose: {
            en: "Respond to inbound leads/support requests that are not full support tickets.",
            fa: "پاسخ به لید/درخواست‌هایی که تیکت کامل پشتیبانی نیستند.",
          },
          howTo: [
            {
              en: "Open Contact Messages, read threads, mark handled according to your process.",
              fa: "Contact Messages را باز کنید، بخوانید، طبق فرایند handle کنید.",
            },
          ],
          related: ["forms", "support-tickets", "email-accounts", "site-reports"],
        },
        {
          id: "site-reports",
          title: { en: "Site reports", fa: "گزارش‌های سایت" },
          adminPath: "/messages/reports",
          summary: {
            en: "Visitor reports of bugs, broken pages, wrong content and inappropriate content. Members of website 1 see every site.",
            fa: "گزارش بازدیدکننده از باگ، صفحه خراب، محتوای نادرست و محتوای نامناسب. اعضای وب‌سایت ۱ همه سایت‌ها را می‌بینند.",
          },
          purpose: {
            en: "Give the site manager a queue for problems visitors saw, separate from the contact form.",
            fa: "برای مدیر سایت یک صف از مشکلاتی که بازدیدکننده دیده، جدا از فرم تماس.",
          },
          howTo: [
            {
              en: "Open Site Reports, read the message and the page URL, then set the status to in review, resolved or dismissed. An optional admin note stays on the report.",
              fa: "Site Reports را باز کنید، پیام و آدرس صفحه را بخوانید، سپس وضعیت را روی در حال بررسی، حل‌شده یا ردشده بگذارید. یادداشت ادمین اختیاری روی همان گزارش می‌ماند.",
            },
            {
              en: "A new report emails the address stored on the website (**Manager email**) with the Site report template, and also notifies that site's admins in the panel.",
              fa: "گزارش جدید به ایمیل ذخیره‌شده روی وب‌سایت (**ایمیل مدیر**) با قالب Site report می‌رود و به ادمین‌های همان سایت در پنل هم اطلاع می‌دهد.",
            },
            {
              en: "Visitors send a report from **Report a problem** in the public footer (`/Home/Report`). The same captcha as the contact form is required.",
              fa: "بازدیدکننده از **گزارش مشکل** در پاورقی سایت (`/Home/Report`) می‌فرستد. همان کپچای فرم تماس لازم است.",
            },
          ],
          related: ["contact-messages", "email-templates"],
        },
        {
          id: "email-accounts",
          title: { en: "Email accounts", fa: "حساب‌های ایمیل" },
          adminPath: "/messages/email-accounts",
          summary: {
            en: "SMTP senders per purpose: No-Reply, Support, Sales, Marketing, …",
            fa: "فرستنده SMTP per کاربرد: No-Reply، Support، Sales، Marketing، …",
          },
          purpose: {
            en: "Register real mailboxes/SMTP credentials the platform uses to send mail.",
            fa: "ثبت صندوق/SMTP واقعی که پلتفرم برای ارسال ایمیل استفاده می‌کند.",
          },
          howTo: [
            {
              en: "Create one account per purpose; test send if available.",
              fa: "به ازای هر کاربرد یک حساب بسازید؛ در صورت وجود ارسال آزمایشی کنید.",
            },
            {
              en: "Keep secrets out of source control; rotate passwords when staff changes.",
              fa: "secret را در سورس نگذارید؛ با تغییر نیرو رمز را بچرخانید.",
            },
          ],
          tips: [
            {
              en: "**A website with no email account of its own sends through website 1's.** The order tried is: the site's account of the needed type → the site's default account → any active account of the site → then the same three on website 1. So notifications to a site owner still arrive on a site that never configured email. An active account with no mail server or no from-address is skipped instead of breaking the send.",
              fa: "**سایتی که حساب ایمیل خودش را ندارد، از طریق حساب سایت ۱ ارسال می‌کند.** ترتیب انتخاب: حساب هم‌نوعِ خود سایت ← حساب پیش‌فرض سایت ← هر حساب فعال سایت ← و بعد همین سه مورد روی سایت ۱. پس نوتیفیکیشن صاحب سایتی که ایمیل تنظیم نکرده هم می‌رسد. حساب فعالی که سرور یا آدرس فرستنده ندارد نادیده گرفته می‌شود تا ارسال خراب نشود.",
            },
            {
              en: "SMS does **not** work this way: a site without its own gateway sends no SMS at all (see SMS gateways). WhatsApp follows the email rule and falls back to website 1's gateway.",
              fa: "پیامک این‌طور نیست: سایتی که درگاه خودش را ندارد اصلاً پیامک نمی‌فرستد (به «درگاه‌های پیامک» ببینید). واتس‌اپ از قانون ایمیل پیروی می‌کند و به درگاه سایت ۱ برمی‌گردد.",
            },
          ],
          related: ["email-templates", "sms-gateways", "settings"],
        },
        {
          id: "email-templates",
          title: { en: "Email templates", fa: "قالب‌های ایمیل" },
          adminPath: "/messages/email-templates",
          summary: {
            en: "Subject & HTML for system emails; website overrides built-in defaults.",
            fa: "موضوع و HTML ایمیل‌های سیستم؛ وب‌سایت پیش‌فرض داخلی را override می‌کند.",
          },
          purpose: {
            en: "Customize OTP, order, support, and other automated messages per site/language.",
            fa: "سفارشی‌سازی OTP، سفارش، پشتیبانی و دیگر پیام‌های خودکار per سایت/زبان.",
          },
          howTo: [
            {
              en: "Open a template, edit subject/body per language, keep required placeholders intact.",
              fa: "یک قالب را باز کنید، موضوع/بدنه per زبان را ویرایش کنید، placeholderهای لازم را حفظ کنید.",
            },
          ],
          tips: [
            {
              en: "Until you customize a template, the system uses the built-in default.",
              fa: "تا وقتی سفارشی نکنید، سیستم از پیش‌فرض داخلی استفاده می‌کند.",
            },
          ],
          related: ["email-accounts", "orders", "support-tickets"],
        },
        {
          id: "sms-gateways",
          title: { en: "SMS gateways", fa: "درگاه‌های پیامک" },
          adminPath: "/messages/sms-gateways",
          summary: {
            en: "Per-website SMS providers used for one-time codes and shipment notices.",
            fa: "درگاه‌های پیامک هر وب‌سایت برای کد یک‌بارمصرف و اطلاع ارسال مرسوله.",
          },
          purpose: {
            en: "Register the SMS provider a website sends through. Until one exists, mobile-only sign-up and mobile password reset are **refused** rather than silently failing — the customer would otherwise be told a code was sent that never arrives.",
            fa: "ثبت درگاهی که وب‌سایت با آن پیامک می‌فرستد. تا وقتی یکی نباشد، ثبت‌نام و بازیابی رمز فقط-با-موبایل **رد می‌شود** نه اینکه بی‌صدا شکست بخورد — وگرنه به مشتری گفته می‌شود کدی فرستاده شده که هرگز نمی‌رسد.",
          },
          howTo: [
            {
              en: "Add a gateway, pick the provider, paste its credentials, and use **Test** to send yourself a probe message before enabling it.",
              fa: "یک درگاه اضافه کنید، provider را انتخاب و اعتبارنامه‌اش را وارد کنید، و پیش از فعال‌سازی با **آزمایش** یک پیام به خودتان بفرستید.",
            },
            {
              en: "Several gateways can be registered; the active one with the lowest sort order sends. A gateway missing a required credential is skipped, so a half-filled row cannot silently take over sending.",
              fa: "می‌توان چند درگاه ثبت کرد؛ فعالِ با کمترین ترتیب می‌فرستد. درگاهی که اعتبارنامه لازم را ندارد رد می‌شود، پس یک ردیف ناقص نمی‌تواند بی‌صدا ارسال را در دست بگیرد.",
            },
            {
              en: "**Every website needs its own gateway — there is no fallback to website 1.** A text goes out under the sender line and billing account of whoever owns the gateway, so one site never borrows another's. Email and WhatsApp deliberately do fall back to website 1.",
              fa: "**هر سایت باید درگاه خودش را داشته باشد — هیچ fallback به سایت ۱ وجود ندارد.** پیامک با خط فرستنده و حساب مالی صاحب همان درگاه ارسال می‌شود، پس هیچ سایتی از درگاه سایت دیگر استفاده نمی‌کند. ایمیل و واتس‌اپ عمداً به سایت ۱ برمی‌گردند.",
            },
          ],
          sections: [
            {
              title: { en: "Built-in providers", fa: "providerهای آماده" },
              items: [
                {
                  en: "**Iranian:** Kavenegar, SMS.ir, MelliPayamak / Farapayamak, Ghasedak, IPPanel / FarazSMS.",
                  fa: "**ایرانی:** کاوه‌نگار، SMS.ir، ملی‌پیامک/فراپیامک، قاصدک، آی‌پی‌پنل/فراز اس‌ام‌اس.",
                },
                {
                  en: "**International:** Twilio, Vonage (Nexmo).",
                  fa: "**بین‌المللی:** Twilio، Vonage (نکسمو).",
                },
                {
                  en: "**Custom HTTP gateway** — any panel that accepts a plain GET or POST can be configured here with a URL, body and headers using the `{to}`, `{from}`, `{text}` and `{countryCode}` placeholders. No new build is needed to add a provider this way.",
                  fa: "**درگاه HTTP سفارشی** — هر پنلی که GET یا POST ساده می‌پذیرد با آدرس، بدنه و هدر و placeholderهای `{to}`، `{from}`، `{text}` و `{countryCode}` تنظیم می‌شود. برای افزودن provider از این راه نیازی به بیلد جدید نیست.",
                },
              ],
            },
          ],
          tips: [
            {
              en: "Message bodies are never written to the application log. Every send (and every **Test**) appears in the **Send log**; one-time codes are recorded there without their text.",
              fa: "متن پیام هرگز در لاگ برنامه نوشته نمی‌شود. هر ارسال (و هر **آزمایش**) در **گزارش ارسال پیام** ثبت می‌شود؛ کدهای یک‌بارمصرف بدون متن ثبت می‌شوند.",
            },
            {
              en: "Managing gateways needs the **messages.gateways** permission (it also covers WhatsApp gateways).",
              fa: "مدیریت درگاه‌ها به دسترسی **messages.gateways** نیاز دارد (درگاه‌های واتس‌اپ را هم شامل می‌شود).",
            },
          ],
          related: ["email-accounts", "whatsapp-gateways", "message-log", "clients", "settings"],
          relatedApi: ["auth"],
        },
        {
          id: "whatsapp-gateways",
          title: { en: "WhatsApp gateways", fa: "درگاه‌های واتس‌اپ" },
          adminPath: "/messages/whatsapp-gateways",
          summary: {
            en: "Per-website WhatsApp providers used for order notices, admin alerts and messages sent by hand.",
            fa: "درگاه‌های واتس‌اپ هر وب‌سایت برای اطلاع سفارش، هشدارهای مدیریت و پیام‌های دستی.",
          },
          purpose: {
            en: "Register the WhatsApp provider a website sends through. **A website without a working gateway of its own sends through website 1's**, like email — so configuring one on website 1 covers every site.",
            fa: "ثبت درگاهی که وب‌سایت با آن پیام واتس‌اپ می‌فرستد. **سایتی که درگاه فعال خودش را ندارد از درگاه سایت ۱ استفاده می‌کند**، مثل ایمیل — پس یک درگاه روی سایت ۱ همه سایت‌ها را پوشش می‌دهد.",
          },
          howTo: [
            {
              en: "Add a gateway, choose the provider, fill in its credentials, then use **Send test** to message your own number.",
              fa: "یک درگاه اضافه کنید، provider را انتخاب و اعتبارنامه را وارد کنید، سپس با **ارسال آزمایشی** به شماره خودتان پیام بدهید.",
            },
            {
              en: "As with SMS, the active gateway with the lowest sort order sends, and a gateway missing a required credential is skipped.",
              fa: "مثل پیامک، درگاه فعال با کمترین ترتیب ارسال می‌کند و درگاهی که اعتبارنامه لازم را ندارد نادیده گرفته می‌شود.",
            },
          ],
          sections: [
            {
              title: { en: "Built-in providers", fa: "providerهای آماده" },
              items: [
                {
                  en: "**WhatsApp Cloud API (Meta)** — the official API. Needs a permanent access token and the Phone Number ID. Meta only delivers free text within 24 hours of the customer's last message; set an approved **template name** (one `{{1}}` body variable) to reach anyone at any time.",
                  fa: "**WhatsApp Cloud API (متا)** — API رسمی. به توکن دسترسی دائمی و Phone Number ID نیاز دارد. متا متن آزاد را فقط تا ۲۴ ساعت پس از آخرین پیام مشتری تحویل می‌دهد؛ برای ارسال در هر زمان یک **نام قالب** تأییدشده (با یک متغیر `{{1}}`) تنظیم کنید.",
                },
                {
                  en: "**Twilio WhatsApp**, **UltraMsg**, **Green API**.",
                  fa: "**Twilio WhatsApp**، **UltraMsg**، **Green API**.",
                },
                {
                  en: "**Custom HTTP gateway** — same as for SMS; `{to}` is the international number without +.",
                  fa: "**درگاه HTTP سفارشی** — مانند پیامک؛ `{to}` شماره بین‌المللی بدون + است.",
                },
              ],
            },
          ],
          related: ["sms-gateways", "send-message", "message-log"],
        },
      ],
    },

    /* ───────────────────── Media ───────────────────── */
    {
      id: "media",
      title: { en: "Media", fa: "مدیا" },
      summary: {
        en: "Media library, folders, tags, storage providers, watermarks.",
        fa: "کتابخانه مدیا، پوشه، تگ، ذخیره‌سازی، واترمارک.",
      },
      pages: [
        {
          id: "media-library",
          title: { en: "Media library", fa: "کتابخانه مدیا" },
          adminPath: "/media",
          summary: {
            en: "Upload, browse, preview, and pick files used across content and catalog.",
            fa: "آپلود، مرور، پیش‌نمایش و انتخاب فایل برای محتوا و کاتالوگ.",
          },
          purpose: {
            en: "Central asset manager (images and files) with folder/tag organization.",
            fa: "مدیر مرکزی دارایی (تصویر و فایل) با سازمان پوشه/تگ.",
          },
          howTo: [
            {
              en: "Open Media Library → upload via dialog, organize into folders, tag for search.",
              fa: "Media Library → آپلود از دیالوگ، پوشه‌بندی، تگ برای جستجو.",
            },
            {
              en: "From product/post editors, use the file picker to attach existing assets.",
              fa: "از ادیتور محصول/پست با file picker دارایی موجود را وصل کنید.",
            },
            {
              en: "Uploaded/renamed file names are automatically cleaned up to be URL-safe (spaces and unsafe characters become dashes) — this happens on the server, so it applies however the file was named.",
              fa: "نام فایل‌های آپلودشده/تغییرنام‌یافته خودکار برای URL امن می‌شوند (فاصله و کاراکترهای ناامن به خط تیره تبدیل می‌شوند) — این کار سمت سرور انجام می‌شود، پس صرف‌نظر از نام اصلی فایل اعمال می‌شود.",
            },
            {
              en: "Open a file's details and use \"Replace file\" to swap its content (e.g. fix a wrong image) without breaking anything that already links to it — the file keeps the exact same ID and URL, only the bytes behind it change.",
              fa: "جزئیات یک فایل را باز کنید و از «Replace file» برای تعویض محتوای آن استفاده کنید (مثلاً اصلاح یک تصویر اشتباه) بدون این‌که چیزی که از قبل به آن لینک شده خراب شود — فایل دقیقاً همان آیدی و URL را حفظ می‌کند، فقط محتوای پشت آن تغییر می‌کند.",
            },
          ],
          related: ["media-folders", "media-tags", "storage", "watermark", "products", "posts"],
        },
        {
          id: "media-folders",
          title: { en: "Media folders", fa: "پوشه‌های مدیا" },
          adminPath: "/media/folders",
          summary: {
            en: "Folder tree for organizing library files.",
            fa: "درخت پوشه برای نظم فایل‌های کتابخانه.",
          },
          purpose: {
            en: "Keep large libraries navigable (products, banners, documents).",
            fa: "کتابخانه‌های بزرگ را قابل‌پیمایش نگه می‌دارد (محصول، بنر، سند).",
          },
          howTo: [
            {
              en: "Create a folder hierarchy that matches your team’s mental model, then move uploads into it.",
              fa: "سلسله‌مراتب پوشه مطابق ذهن تیم بسازید، بعد آپلودها را جابه‌جا کنید.",
            },
          ],
          related: ["media-library", "media-tags"],
        },
        {
          id: "media-tags",
          title: { en: "Media tags", fa: "برچسب‌های مدیا" },
          adminPath: "/media/tags",
          summary: {
            en: "Labels for filtering media assets quickly.",
            fa: "برچسب برای فیلتر سریع دارایی‌های مدیا.",
          },
          purpose: {
            en: "Cross-cutting organization when folders alone are not enough.",
            fa: "سازمان‌دهی عرضی وقتی فقط پوشه کافی نیست.",
          },
          howTo: [
            {
              en: "Define tags, apply them in the library, filter by tag when picking files.",
              fa: "تگ تعریف کنید، در کتابخانه بزنید، هنگام انتخاب فایل فیلتر کنید.",
            },
          ],
          related: ["media-library"],
        },
        {
          id: "storage",
          title: { en: "Storage", fa: "ذخیره‌سازی" },
          adminPath: "/media/storage",
          summary: {
            en: "Configure where files live (local/cloud providers such as S3, Azure, …).",
            fa: "پیکربندی محل فایل‌ها (لوکال/ابر مثل S3، Azure، …).",
          },
          purpose: {
            en: "Connect Dotnetable to object storage so media scales beyond the app server disk.",
            fa: "اتصال Dotnetable به object storage تا مدیا فراتر از دیسک سرور اپ مقیاس شود.",
          },
          howTo: [
            {
              en: "Open Storage settings, choose provider, enter credentials/bucket, save, test upload.",
              fa: "تنظیمات Storage را باز کنید، provider را انتخاب کنید، credential/bucket بدهید، ذخیره و آپلود آزمایشی.",
            },
          ],
          tips: [
            {
              en: "Wrong credentials break all new uploads — keep a rollback plan.",
              fa: "credential اشتباه همه آپلودهای جدید را می‌شکند — برنامه برگشت داشته باشید.",
            },
          ],
          related: ["media-library", "watermark"],
        },
        {
          id: "watermark",
          title: { en: "Watermark", fa: "واترمارک" },
          adminPath: "/media/watermark",
          summary: {
            en: "Automatic watermarking rules for images (brand protection).",
            fa: "قوانین واترمارک خودکار تصاویر (حفاظت برند).",
          },
          purpose: {
            en: "Apply the site watermark when an image is uploaded. On a platform, website 1 also keeps a clean copy: subsidiary sites show that copy, or /media/i when they have their own watermark. The clean file is stamped on request and its CDN address is not given to the visitor.",
            fa: "هنگام آپلود، واترمارک سایت روی تصویر می‌نشیند. در حالت پلتفرم سایت ۱ یک نسخه خام هم نگه می‌دارد: سایت‌های زیرمجموعه همان را می‌بینند، یا اگر واترمارک خودشان روشن باشد آدرس /media/i می‌گیرند. فایل خام در لحظه مهر می‌شود و آدرس CDN آن به بازدیدکننده داده نمی‌شود.",
          },
          howTo: [
            {
              en: "Configure watermark image/position/opacity; verify on a sample upload. Platform mode only changes catalog images owned by website 1. Older files that have no clean copy stay as they were stored.",
              fa: "تصویر/موقعیت/شفافیت واترمارک را تنظیم کنید؛ روی آپلود نمونه تست کنید. حالت پلتفرم فقط عکس‌های کاتالوگ سایت ۱ را عوض می‌کند. فایل‌های قدیمی که نسخه خام ندارند همان‌طور که ذخیره شده‌اند می‌مانند.",
            },
          ],
          related: ["media-library", "storage"],
        },
      ],
    },

    /* ───────────────────── Administration / initial data ───────────────────── */
    {
      id: "administration",
      title: { en: "Administration / initial data", fa: "اداره / داده اولیه" },
      summary: {
        en: "Countries, states, cities, admin language catalog, admin translations.",
        fa: "کشور، استان، شهر، کاتالوگ زبان ادمین، ترجمه‌های ادمین.",
      },
      pages: [
        {
          id: "initial-countries",
          title: { en: "Countries", fa: "کشورها" },
          adminPath: "/initial-data/countries",
          summary: {
            en: "Reference data for countries used by addresses, shipping, and selectors.",
            fa: "داده مرجع کشورها برای آدرس، ارسال و انتخاب‌گرها.",
          },
          access: { en: "Super admin / master only", fa: "فقط سوپرادمین / مستر" },
          purpose: {
            en: "Shared geo foundation for the whole instance.",
            fa: "پایه جغرافیایی مشترک برای کل نمونه.",
          },
          howTo: [
            {
              en: "Maintain country list; then add states and cities beneath.",
              fa: "فهرست کشور را نگه دارید؛ بعد استان و شهر زیرش بسازید.",
            },
          ],
          related: ["initial-states", "initial-cities", "shipping"],
        },
        {
          id: "initial-states",
          title: { en: "States / provinces", fa: "استان‌ها" },
          adminPath: "/initial-data/states",
          summary: {
            en: "State/province reference data under countries.",
            fa: "داده مرجع استان/ایالت زیر کشورها.",
          },
          access: { en: "Super admin / master only", fa: "فقط سوپرادمین / مستر" },
          purpose: {
            en: "Second level of address hierarchy.",
            fa: "سطح دوم سلسله‌مراتب آدرس.",
          },
          howTo: [
            {
              en: "Select country context, create/edit states used by city lists and shipping.",
              fa: "زمینه کشور را انتخاب کنید، استان‌های مورد استفاده شهر و ارسال را بسازید/ویرایش کنید.",
            },
          ],
          related: ["initial-countries", "initial-cities"],
        },
        {
          id: "initial-cities",
          title: { en: "Cities", fa: "شهرها" },
          adminPath: "/initial-data/cities",
          summary: {
            en: "City reference data for address pickers and logistics.",
            fa: "داده مرجع شهر برای انتخاب آدرس و لجستیک.",
          },
          access: { en: "Super admin / master only", fa: "فقط سوپرادمین / مستر" },
          purpose: {
            en: "Leaf level of geo reference used widely in checkout and profiles.",
            fa: "سطح برگ geo که در تسویه و پروفایل زیاد استفاده می‌شود.",
          },
          howTo: [
            {
              en: "Create cities under the correct state; keep names consistent with postal realities.",
              fa: "شهرها را زیر استان درست بسازید؛ نام‌ها را با واقعیت پستی هماهنگ نگه دارید.",
            },
          ],
          related: ["initial-states", "shipping", "clients"],
        },
        {
          id: "languages-catalog",
          title: { en: "Language catalog (Admin UI)", fa: "کاتالوگ زبان (UI ادمین)" },
          adminPath: "/languages",
          summary: {
            en: "Admin panel language catalog only (WebsiteID empty). Controls which languages the admin UI can switch to.",
            fa: "فقط کاتالوگ زبان پنل ادمین (WebsiteID خالی). مشخص می‌کند UI ادمین به چه زبان‌هایی سوییچ کند.",
          },
          access: { en: "Super admin / master only", fa: "فقط سوپرادمین / مستر" },
          purpose: [
            {
              en: "Not the same as Website → Languages (storefront languages).",
              fa: "همان Website → Languages (زبان استورفرانت) نیست.",
            },
            {
              en: "Even master site 1 has its own website languages separately.",
              fa: "حتی سایت مستر ۱ هم زبان وب‌سایت جدا دارد.",
            },
          ],
          howTo: [
            {
              en: "Enable admin UI languages operators need; pair with Admin Translations for strings.",
              fa: "زبان‌های UI ادمین لازم اپراتور را فعال کنید؛ با Admin Translations برای رشته‌ها جفت کنید.",
            },
          ],
          related: ["admin-translations", "website-languages"],
        },
        {
          id: "admin-translations",
          title: { en: "Admin translations", fa: "ترجمه‌های ادمین" },
          adminPath: "/translations",
          summary: {
            en: "Localization strings for the Admin panel UI itself.",
            fa: "رشته‌های بومی‌سازی خود UI پنل ادمین.",
          },
          access: { en: "Super admin / master only", fa: "فقط سوپرادمین / مستر" },
          purpose: {
            en: "Translate menu labels and admin screens; separate from storefront translations.",
            fa: "ترجمه برچسب منو و صفحات ادمین؛ جدا از ترجمه‌های استورفرانت.",
          },
          howTo: [
            {
              en: "Search keys, edit per language, add missing keys when new UI ships.",
              fa: "کلید جستجو کنید، per زبان ویرایش کنید، با UI جدید کلید گم‌شده اضافه کنید.",
            },
          ],
          related: ["languages-catalog", "website-translations"],
        },
      ],
    },

    /* ───────────────────── System ───────────────────── */
    {
      id: "system",
      title: { en: "System", fa: "سیستم" },
      summary: {
        en: "Database updates and system-wide settings.",
        fa: "به‌روزرسانی دیتابیس و تنظیمات سراسری سیستم.",
      },
      pages: [
        {
          id: "db-updates",
          title: { en: "DB updates", fa: "به‌روزرسانی دیتابیس" },
          adminPath: "/system/updates",
          summary: {
            en: "Apply pending database schema/data updates after deployments.",
            fa: "اعمال به‌روزرسانی‌های schema/داده دیتابیس بعد از استقرار.",
          },
          access: { en: "Super admin / master only", fa: "فقط سوپرادمین / مستر" },
          purpose: {
            en: "Safe operator surface for running versioned DB updates required by new Admin/API builds.",
            fa: "سطح امن اپراتور برای اجرای آپدیت‌های نسخه‌دار DB لازم برای بیلدهای جدید Admin/API.",
          },
          howTo: [
            {
              en: "After deploying a new version, open DB Updates and apply pending steps in order.",
              fa: "بعد از deploy نسخه جدید، DB Updates را باز کنید و مراحل معلق را به ترتیب اعمال کنید.",
            },
            {
              en: "Backup first on production; never interrupt a long migration without a plan.",
              fa: "در production اول backup؛ مهاجرت طولانی را بدون برنامه قطع نکنید.",
            },
          ],
          tips: [
            {
              en: "If the app redirects to setup or complains about schema, this page is often the fix path.",
              fa: "اگر اپ به setup ببرد یا از schema شکایت کند، اغلب مسیر رفع از این صفحه است.",
            },
          ],
          related: ["settings"],
        },
        {
          id: "settings",
          title: { en: "Settings", fa: "تنظیمات" },
          adminPath: "/settings",
          summary: {
            en: "System-wide configuration: bot protection (Turnstile/math captcha) and shortcuts to email setup.",
            fa: "پیکربندی سراسری: محافظت ربات (Turnstile/math captcha) و میانبر تنظیم ایمیل.",
          },
          access: { en: "Super admin / master only", fa: "فقط سوپرادمین / مستر" },
          purpose: [
            {
              en: "Bot protection for login and forgot-password: Cloudflare Turnstile when keys are set, otherwise math captcha.",
              fa: "محافظت ربات برای لاگین و فراموشی رمز: Turnstile اگر کلید باشد، وگرنه captcha ریاضی.",
            },
            {
              en: "Email SMTP accounts and HTML templates live on their own Messages pages — Settings only links there.",
              fa: "حساب SMTP و قالب HTML در صفحات Messages هستند — Settings فقط لینک می‌دهد.",
            },
          ],
          howTo: [
            {
              en: "Choose Captcha mode (Auto / Turnstile / Math), paste Turnstile keys if used, Save Protection.",
              fa: "حالت Captcha را انتخاب کنید (Auto / Turnstile / Math)، در صورت استفاده کلید Turnstile بگذارید، Save Protection.",
            },
            {
              en: "Use the buttons to jump to Email Accounts and Email Templates.",
              fa: "با دکمه‌ها به Email Accounts و Email Templates بروید.",
            },
          ],
          related: ["email-accounts", "email-templates", "login-logs"],
        },
      ],
    },
  ],
};
