export type Language = 'az' | 'en' | 'tr';

export interface TranslationDictionary {
  nav: {
    home: string;
    menu: string;
    orders: string;
    about: string;
    cart: string;
    login: string;
    register: string;
    profile: string;
    adminPanel: string;
    logout: string;
  };
  hero: {
    badge: string;
    title: string;
    subtitle: string;
    orderNow: string;
    viewMenu: string;
    discountPill1: string;
    discountPill2: string;
    freeDeliveryPill: string;
  };
  home: {
    categoriesTitle: string;
    categoriesSubtitle: string;
    featuredTitle: string;
    featuredSubtitle: string;
    viewAllMenu: string;
    howItWorksTitle: string;
    step1Title: string;
    step1Desc: string;
    step2Title: string;
    step2Desc: string;
    step3Title: string;
    step3Desc: string;
    builderTitle: string;
    builderDesc: string;
    builderCta: string;
    offersTitle: string;
    offer1Title: string;
    offer1Desc: string;
    offer2Title: string;
    offer2Desc: string;
    offer3Title: string;
    offer3Desc: string;
    benefitsTitle: string;
    benefit1Title: string;
    benefit1Desc: string;
    benefit2Title: string;
    benefit2Desc: string;
    benefit3Title: string;
    benefit3Desc: string;
    ctaTitle: string;
    ctaDesc: string;
    ctaButton: string;
  };
  menu: {
    title: string;
    subtitle: string;
    searchPlaceholder: string;
    allCategories: string;
    details: string;
    customize: string;
    addToCart: string;
    emptyTitle: string;
    emptyDesc: string;
    retry: string;
  };
  product: {
    backToMenu: string;
    basePrice: string;
    standardIngredients: string;
    requiredIngredients: string;
    removableIngredients: string;
    addableIngredients: string;
    requiredLock: string;
    removedTag: string;
    addedTag: string;
    quantity: string;
    summaryTitle: string;
    removals: string;
    additions: string;
    unitPrice: string;
    estimatedTotal: string;
    serverVerified: string;
    loginForServerPrice: string;
    addToCart: string;
    updateCartItem: string;
    addedSuccess: string;
  };
  cart: {
    title: string;
    emptyTitle: string;
    emptyDesc: string;
    browseMenu: string;
    clearCart: string;
    edit: string;
    remove: string;
    subtotal: string;
    discount: string;
    deliveryFee: string;
    free: string;
    total: string;
    proceedToCheckout: string;
    viewFullCart: string;
    estimateNote: string;
  };
  checkout: {
    title: string;
    subtitle: string;
    orderTypeLabel: string;
    deliveryAddressLabel: string;
    deliveryAddressPlaceholder: string;
    summaryTitle: string;
    demoNoticeTitle: string;
    demoNoticeBody: string;
    placeOrder: string;
    placingOrder: string;
    serverPreviewActive: string;
    priceChangeWarning: string;
    orderSuccess: string;
  };
  auth: {
    loginTitle: string;
    loginSubtitle: string;
    registerTitle: string;
    registerSubtitle: string;
    fullName: string;
    email: string;
    password: string;
    confirmPassword: string;
    signIn: string;
    signingIn: string;
    createAccount: string;
    creatingAccount: string;
    noAccount: string;
    haveAccount: string;
    sessionNotice: string;
    sessionExpiredBanner: string;
    passwordHint: string;
  };
  orders: {
    myOrdersTitle: string;
    myOrdersSubtitle: string;
    orderDetails: string;
    orderId: string;
    createdAt: string;
    orderType: string;
    deliveryAddress: string;
    items: string;
    cancelOrder: string;
    cancelConfirmTitle: string;
    cancelConfirmBody: string;
    trackTitle: string;
    cancelledNotice: string;
    noOrders: string;
    noOrdersDesc: string;
    livePollingActive: string;
    historicalNote: string;
    status: Record<'Pending' | 'Confirmed' | 'Preparing' | 'Ready' | 'Completed' | 'Cancelled', string>;
    types: Record<'DineIn' | 'Takeaway' | 'Delivery', string>;
  };
  profile: {
    title: string;
    subtitle: string;
    role: string;
    status: string;
    active: string;
    inactive: string;
    memberSince: string;
    viewOrders: string;
  };
  admin: {
    dashboard: string;
    orders: string;
    categories: string;
    products: string;
    ingredients: string;
    reports: string;
    account: string;
    backToStore: string;
    totalOrders: string;
    completedOrders: string;
    activeOrders: string;
    cancelledOrders: string;
    totalRevenue: string;
    averageOrder: string;
    statusDistribution: string;
    topProducts: string;
    recentOrders: string;
    exportCsv: string;
    fromDate: string;
    toDate: string;
    applyFilter: string;
    resetFilter: string;
    create: string;
    edit: string;
    save: string;
    cancel: string;
    activate: string;
    deactivate: string;
    configureIngredients: string;
  };
  common: {
    loading: string;
    retry: string;
    confirm: string;
    cancel: string;
    close: string;
    previous: string;
    next: string;
    page: string;
    of: string;
    errorTitle: string;
    notFoundTitle: string;
    notFoundDesc: string;
    forbiddenTitle: string;
    forbiddenDesc: string;
    goHome: string;
    footerTagline: string;
    rightsReserved: string;
  };
}

export const translations: Record<Language, TranslationDictionary> = {
  az: {
    nav: {
      home: 'Ana səhifə',
      menu: 'Menyu',
      orders: 'Sifarişlərim',
      about: 'Haqqımızda',
      cart: 'Səbət',
      login: 'Daxil ol',
      register: 'Qeydiyyat',
      profile: 'Profilim',
      adminPanel: 'Admin Panel',
      logout: 'Çıxış',
    },
    hero: {
      badge: 'Təzə bişirilir · Serverdə dəqiq qiymət',
      title: 'Dadını özün yarat.',
      subtitle:
        'Hər burgeri öz zövqünə görə qat-qat fərdiləşdir, 30 AZN-dən başlayan avtomatik endirimlərdən yararlan və sifarişini canlı izlə.',
      orderNow: 'İndi sifariş et',
      viewMenu: 'Menyuya bax',
      discountPill1: '30 AZN+ → 10% endirim',
      discountPill2: '50 AZN+ → 15% endirim',
      freeDeliveryPill: '50 AZN+ → Pulsuz çatdırılma',
    },
    home: {
      categoriesTitle: 'Populyar kateqoriyalar',
      categoriesSubtitle: 'İsti burgerlərdən xırtıldayan kartof qızartmasına qədər bütün aktiv menyu bölmələri.',
      featuredTitle: 'Seçilmiş menyu məhsulları',
      featuredSubtitle: 'Birbaşa QuickBite mətbəxindən hazırda sifarişə açıq məhsullar.',
      viewAllMenu: 'Tam menyuya bax',
      howItWorksTitle: 'Sifariş necə işləyir?',
      step1Title: '1. Seç və fərdiləşdir',
      step1Desc: 'Sevdiyin burgeri seç, icazə verilən inqrediyentləri çıxar və ya əlavə qat artır.',
      step2Title: '2. Avtomatik endirim qazan',
      step2Desc: 'Səbət məbləğinə görə 10% və ya 15% endirim və pulsuz çatdırılma dərhal hesablanır.',
      step3Title: '3. Canlı izlə',
      step3Desc: 'Sifarişin Gözləmədə mərhələsindən Tamamlandı mərhələsinə qədər real vaxtda yenilənir.',
      builderTitle: 'Burgerini özün yığ',
      builderDesc:
        'Soğanı çıxar (-0.20 AZN), əlavə çedar pendiri əlavə et (+1.00 AZN) — məcburi inqrediyentlər qorunur, yekun qiymət isə birbaşa serverdə dəqiq hesablanır.',
      builderCta: 'Fərdiləşdirməyə başla',
      offersTitle: 'Avtomatik endirim və çatdırılma şərtləri',
      offer1Title: '10% Avtomatik Endirim',
      offer1Desc: '30.00 AZN – 49.99 AZN arası bütün sifarişlərdə avtomatik tətbiq olunur.',
      offer2Title: '15% Avtomatik Endirim',
      offer2Desc: '50.00 AZN və yuxarı sifarişlərdə ən yüksək endirim dərəcəsi aktivləşir.',
      offer3Title: 'Pulsuz Çatdırılma',
      offer3Desc: 'Endirimdən əvvəlki məbləğ 50.00 AZN və yuxarı olduqda çatdırılma 0.00 AZN-dir (aşağı olduqda 2.50 AZN).',
      benefitsTitle: 'Niyə QuickBite?',
      benefit1Title: 'Şəffaf server qiymətləndirməsi',
      benefit1Desc: 'Sifariş təsdiqlənməzdən əvvəl hər inqrediyent, endirim və çatdırılma haqqı dəqiq göstərilir.',
      benefit2Title: 'Qorunan sifariş tarixçəsi',
      benefit2Desc: 'Verdiyiniz sifarişin qiymətləri və tərkibi tarixi snapshot kimi dəyişməz saxlanılır.',
      benefit3Title: 'Üç çevik təhvil növü',
      benefit3Desc: 'Restoranda, Özüm götürəcəyəm və ya ünvanınıza Çatdırılma seçimi ilə rahat sifariş.',
      ctaTitle: 'Aclıq gözləmir — sifarişini elə indi hazırla',
      ctaDesc: 'Menyunu kəşf et, inqrediyentləri seç və saniyələr ərzində sifarişini göndər.',
      ctaButton: 'Menyuya keç',
    },
    menu: {
      title: 'QuickBite Menyusu',
      subtitle: 'Bütün aktiv və sifarişə hazır məhsullar. Axtar, kateqoriyaya görə süz və fərdiləşdir.',
      searchPlaceholder: 'Məhsul axtar (məs. Cheeseburger, Fries)...',
      allCategories: 'Hamısı',
      details: 'Ətraflı',
      customize: 'Fərdiləşdir',
      addToCart: 'Səbətə at',
      emptyTitle: 'Uyğun məhsul tapılmadı',
      emptyDesc: 'Axtarış sözünü və ya seçilmiş kateqoriyanı dəyişib yenidən yoxlayın.',
      retry: 'Yenidən yüklə',
    },
    product: {
      backToMenu: 'Menyuya qayıt',
      basePrice: 'Baza qiyməti',
      standardIngredients: 'Standart inqrediyentlər',
      requiredIngredients: 'Məcburi (çıxarıla bilməz)',
      removableIngredients: 'Çıxarıla bilən',
      addableIngredients: 'Əlavə edilə bilən',
      requiredLock: 'Məcburi',
      removedTag: 'Çıxarıldı',
      addedTag: 'Əlavə edildi',
      quantity: 'Say',
      summaryTitle: 'Qiymət xülasəsi',
      removals: 'Çıxarılan endirimlər',
      additions: 'Əlavə inqrediyentlər',
      unitPrice: 'Vahid qiymət',
      estimatedTotal: 'Təxmini sətir cəmi',
      serverVerified: 'Server tərəfindən təsdiqlənmiş qiymət',
      loginForServerPrice: 'Dəqiq server yoxlaması üçün müştəri kimi daxil olun',
      addToCart: 'Səbətə əlavə et',
      updateCartItem: 'Səbəti yenilə',
      addedSuccess: 'Məhsul səbətə əlavə edildi',
    },
    cart: {
      title: 'Səbətiniz',
      emptyTitle: 'Səbətiniz boşdur',
      emptyDesc: 'Menyudan sevdiyiniz məhsulları seçib fərdiləşdirə bilərsiniz.',
      browseMenu: 'Menyuya bax',
      clearCart: 'Səbəti təmizlə',
      edit: 'Düzəliş et',
      remove: 'Sil',
      subtotal: 'Ara cəm',
      discount: 'Avtomatik endirim',
      deliveryFee: 'Çatdırılma haqqı',
      free: 'Pulsuz',
      total: 'Yekun məbləğ',
      proceedToCheckout: 'Sifarişi rəsmiləşdir',
      viewFullCart: 'Tam səbət səhifəsi',
      estimateNote: 'Yekun məbləğ sifariş anında server tərəfindən yenidən təsdiqlənir.',
    },
    checkout: {
      title: 'Sifarişin rəsmiləşdirilməsi',
      subtitle: 'Təhvil növünü seçin, serverdə hesablanan yekun məbləği yoxlayın və sifarişi təsdiqləyin.',
      orderTypeLabel: 'Təhvil növü',
      deliveryAddressLabel: 'Çatdırılma ünvanı',
      deliveryAddressPlaceholder: 'Məs: 28 May küçəsi 14, Bakı',
      summaryTitle: 'Server tərəfindən hesablanmış xülasə',
      demoNoticeTitle: 'Onlayn ödənişsiz demo sifariş sistemi',
      demoNoticeBody: 'Bu tətbiq akademik nümayiş platformasıdır — real bank kartı və ya onlayn ödəniş tələb olunmur.',
      placeOrder: 'Sifarişi təsdiqlə',
      placingOrder: 'Sifariş göndərilir...',
      serverPreviewActive: 'Server qiymət önizləməsi aktivdir',
      priceChangeWarning: 'Bəzi məhsulların qiyməti və ya mövcudluğu dəyişib. Yenilənmiş server qiymətləri göstərilir.',
      orderSuccess: 'Sifarişiniz uğurla yaradıldı!',
    },
    auth: {
      loginTitle: 'Yenidən xoş gəlmisiniz',
      loginSubtitle: 'Sifariş vermək və ya idarəetmə panelinə daxil olmaq üçün hesabınıza girin.',
      registerTitle: 'Yeni müştəri hesabı',
      registerSubtitle: 'Saniyələr ərzində qeydiyyatdan keçin və burgerinizi özünüz yaradın.',
      fullName: 'Ad və soyad',
      email: 'E-poçt ünvanı',
      password: 'Şifrə',
      confirmPassword: 'Şifrənin təkrarı',
      signIn: 'Daxil ol',
      signingIn: 'Daxil olunur...',
      createAccount: 'Qeydiyyatdan keç',
      creatingAccount: 'Hesab yaradılır...',
      noAccount: 'Hesabınız yoxdur?',
      haveAccount: 'Artıq hesabınız var?',
      sessionNotice: 'Təhlükəsizlik səbəbilə JWT token yalnız yaddaşda saxlanır — səhifə yeniləndikdə yenidən giriş tələb olunur.',
      sessionExpiredBanner: 'Sessiyanızın vaxtı bitib. Davam etmək üçün yenidən daxil olun.',
      passwordHint: 'Minimum 8 simvol, maksimum 72 UTF-8 bayt.',
    },
    orders: {
      myOrdersTitle: 'Sifarişlərim',
      myOrdersSubtitle: 'Bütün aktiv və keçmiş sifarişlərinizin tarixçəsi və statusu.',
      orderDetails: 'Sifariş detalları',
      orderId: 'Sifariş ID',
      createdAt: 'Yaradılma tarixi',
      orderType: 'Sifariş növü',
      deliveryAddress: 'Çatdırılma ünvanı',
      items: 'Sifariş edilən məhsullar',
      cancelOrder: 'Sifarişi ləğv et',
      cancelConfirmTitle: 'Sifarişi ləğv etmək istəyirsiniz?',
      cancelConfirmBody: 'Gözləmədə olan sifariş ləğv edildikdən sonra geri qaytarıla bilməz.',
      trackTitle: 'Sifariş izləmə',
      cancelledNotice: 'Bu sifariş ləğv edilib.',
      noOrders: 'Hələ sifarişiniz yoxdur',
      noOrdersDesc: 'Menyudan ilk sifarişinizi verin və burada canlı izləyin.',
      livePollingActive: 'Aktiv sifariş — status avtomatik yenilənir',
      historicalNote: 'Bütün qiymətlər sifariş verilən anın tarixi snapshot dəyərləridir.',
      status: {
        Pending: 'Gözləmədə',
        Confirmed: 'Təsdiqləndi',
        Preparing: 'Hazırlanır',
        Ready: 'Hazırdır',
        Completed: 'Tamamlandı',
        Cancelled: 'Ləğv edildi',
      },
      types: {
        DineIn: 'Restoranda',
        Takeaway: 'Özüm götürəcəyəm',
        Delivery: 'Çatdırılma',
      },
    },
    profile: {
      title: 'Hesab məlumatlarım',
      subtitle: 'QuickBite hesabınızın serverdən gələn təsdiqlənmiş profil məlumatları.',
      role: 'Rol',
      status: 'Hesab statusu',
      active: 'Aktiv',
      inactive: 'Deaktiv',
      memberSince: 'Qeydiyyat tarixi',
      viewOrders: 'Sifarişlərimə bax',
    },
    admin: {
      dashboard: 'İdarəetmə Paneli',
      orders: 'Sifarişlər',
      categories: 'Kateqoriyalar',
      products: 'Məhsullar',
      ingredients: 'İnqrediyentlər',
      reports: 'Satış Hesabatları',
      account: 'Hesab Məlumatı',
      backToStore: 'Müştəri vitrininə qayıt',
      totalOrders: 'Ümumi Sifariş',
      completedOrders: 'Tamamlanan',
      activeOrders: 'Aktiv Sifarişlər',
      cancelledOrders: 'Ləğv Edilən',
      totalRevenue: 'Ümumi Gəlir',
      averageOrder: 'Orta Sifariş',
      statusDistribution: 'Sifariş Status Bölgüsü',
      topProducts: 'Ən Çox Satılan 5 Məhsul',
      recentOrders: 'Son Sifarişlər',
      exportCsv: 'CSV Yüklə',
      fromDate: 'Başlanğıc tarix',
      toDate: 'Bitmə tarixi',
      applyFilter: 'Tətbiq et',
      resetFilter: 'Sıfırla',
      create: 'Yeni əlavə et',
      edit: 'Redaktə et',
      save: 'Yadda saxla',
      cancel: 'Ləğv et',
      activate: 'Aktiv et',
      deactivate: 'Deaktiv et',
      configureIngredients: 'İnqrediyentlər',
    },
    common: {
      loading: 'Yüklənir...',
      retry: 'Yenidən cəhd et',
      confirm: 'Təsdiqlə',
      cancel: 'İmtina',
      close: 'Bağla',
      previous: 'Əvvəlki',
      next: 'Növbəti',
      page: 'Səhifə',
      of: '/',
      errorTitle: 'Məlumat yüklənərkən xəta baş verdi',
      notFoundTitle: 'Səhifə tapılmadı',
      notFoundDesc: 'Axtardığınız səhifə mövcud deyil və ya köçürülüb.',
      forbiddenTitle: 'Giriş qadağandır',
      forbiddenDesc: 'Bu bölməyə daxil olmaq üçün lazımi rol icazəniz yoxdur.',
      goHome: 'Ana səhifəyə qayıt',
      footerTagline: 'Təzə inqrediyentlər, şəffaf qiymətlər, sürətli xidmət.',
      rightsReserved: 'Bütün hüquqlar qorunur.',
    },
  },
  en: {
    nav: {
      home: 'Home',
      menu: 'Menu',
      orders: 'My Orders',
      about: 'About',
      cart: 'Cart',
      login: 'Sign In',
      register: 'Register',
      profile: 'Profile',
      adminPanel: 'Admin Panel',
      logout: 'Logout',
    },
    hero: {
      badge: 'Made Fresh · Server-Authoritative Pricing',
      title: 'Craft your own taste.',
      subtitle:
        'Customize every burger layer by layer, enjoy automatic discounts starting from 30 AZN, and track your order live.',
      orderNow: 'Order Now',
      viewMenu: 'Explore Menu',
      discountPill1: '30 AZN+ → 10% off',
      discountPill2: '50 AZN+ → 15% off',
      freeDeliveryPill: '50 AZN+ → Free delivery',
    },
    home: {
      categoriesTitle: 'Popular Categories',
      categoriesSubtitle: 'Browse all currently active menu categories from grilled burgers to desserts.',
      featuredTitle: 'Featured Menu Items',
      featuredSubtitle: 'Live available items straight from the QuickBite kitchen.',
      viewAllMenu: 'View Full Menu',
      howItWorksTitle: 'How Ordering Works',
      step1Title: '1. Pick & Customize',
      step1Desc: 'Choose your burger, remove optional ingredients, or add extra toppings.',
      step2Title: '2. Automatic Discounts',
      step2Desc: '10% or 15% tiered discounts and free delivery apply automatically by subtotal.',
      step3Title: '3. Track Live',
      step3Desc: 'Follow your order from Pending through Completed in real time.',
      builderTitle: 'Build Your Perfect Burger',
      builderDesc:
        'Remove onion (-0.20 AZN), add extra cheddar (+1.00 AZN) — required layers stay locked while our server validates every cent.',
      builderCta: 'Start Customizing',
      offersTitle: 'Automatic Discounts & Delivery Rules',
      offer1Title: '10% Automatic Discount',
      offer1Desc: 'Automatically applied to orders from 30.00 AZN up to 49.99 AZN.',
      offer2Title: '15% Automatic Discount',
      offer2Desc: 'Automatically applied to all orders of 50.00 AZN or more.',
      offer3Title: 'Free Delivery',
      offer3Desc: 'Delivery is 0.00 AZN when pre-discount subtotal is 50.00 AZN or more (2.50 AZN below).',
      benefitsTitle: 'Why QuickBite?',
      benefit1Title: 'Transparent Server Pricing',
      benefit1Desc: 'Every ingredient, discount, and delivery fee is verified by the backend before checkout.',
      benefit2Title: 'Immutable Order Snapshots',
      benefit2Desc: 'Your completed orders keep exact historical names and prices forever.',
      benefit3Title: 'Three Fulfillment Options',
      benefit3Desc: 'Choose Dine-In, Takeaway, or Delivery to your doorstep.',
      ctaTitle: 'Hungry? Build your order right now',
      ctaDesc: 'Explore the live menu, tailor your toppings, and submit in seconds.',
      ctaButton: 'Go to Menu',
    },
    menu: {
      title: 'QuickBite Menu',
      subtitle: 'All active, currently available dishes. Search, filter by category, and customize.',
      searchPlaceholder: 'Search products (e.g., Cheeseburger, Fries)...',
      allCategories: 'All',
      details: 'Details',
      customize: 'Customize',
      addToCart: 'Add to Cart',
      emptyTitle: 'No matching products found',
      emptyDesc: 'Try adjusting your search query or selected category.',
      retry: 'Retry',
    },
    product: {
      backToMenu: 'Back to Menu',
      basePrice: 'Base Price',
      standardIngredients: 'Standard Ingredients',
      requiredIngredients: 'Required (Locked)',
      removableIngredients: 'Removable',
      addableIngredients: 'Available Add-ons',
      requiredLock: 'Required',
      removedTag: 'Removed',
      addedTag: 'Added',
      quantity: 'Quantity',
      summaryTitle: 'Price Summary',
      removals: 'Removal Discounts',
      additions: 'Added Toppings',
      unitPrice: 'Unit Price',
      estimatedTotal: 'Estimated Line Total',
      serverVerified: 'Server-verified price',
      loginForServerPrice: 'Sign in as Customer for live server verification',
      addToCart: 'Add to Cart',
      updateCartItem: 'Update Cart Item',
      addedSuccess: 'Product added to cart',
    },
    cart: {
      title: 'Your Cart',
      emptyTitle: 'Your cart is empty',
      emptyDesc: 'Pick your favorite dishes from the menu and customize them your way.',
      browseMenu: 'Browse Menu',
      clearCart: 'Clear Cart',
      edit: 'Edit',
      remove: 'Remove',
      subtotal: 'Subtotal',
      discount: 'Automatic Discount',
      deliveryFee: 'Delivery Fee',
      free: 'Free',
      total: 'Total',
      proceedToCheckout: 'Proceed to Checkout',
      viewFullCart: 'Open Full Cart',
      estimateNote: 'Final totals are recalculated authoritatively by the server at checkout.',
    },
    checkout: {
      title: 'Checkout',
      subtitle: 'Select fulfillment type, review server-calculated totals, and confirm your order.',
      orderTypeLabel: 'Order Type',
      deliveryAddressLabel: 'Delivery Address',
      deliveryAddressPlaceholder: 'e.g., 28 May Street 14, Baku',
      summaryTitle: 'Server-Calculated Summary',
      demoNoticeTitle: 'Demo Ordering System (No Online Payment)',
      demoNoticeBody: 'This is an academic demonstration platform — no real credit card or online payment is processed.',
      placeOrder: 'Place Order',
      placingOrder: 'Submitting Order...',
      serverPreviewActive: 'Live server preview active',
      priceChangeWarning: 'Some item prices or availability changed. Updated server totals are shown.',
      orderSuccess: 'Order placed successfully!',
    },
    auth: {
      loginTitle: 'Welcome back',
      loginSubtitle: 'Sign in to place orders or access the restaurant admin panel.',
      registerTitle: 'Create Customer Account',
      registerSubtitle: 'Join QuickBite in seconds and start crafting your meals.',
      fullName: 'Full Name',
      email: 'Email Address',
      password: 'Password',
      confirmPassword: 'Confirm Password',
      signIn: 'Sign In',
      signingIn: 'Signing In...',
      createAccount: 'Create Account',
      creatingAccount: 'Creating Account...',
      noAccount: 'New to QuickBite?',
      haveAccount: 'Already have an account?',
      sessionNotice: 'For security, JWT tokens are kept in memory only — refreshing the page requires signing in again.',
      sessionExpiredBanner: 'Your session has expired. Please sign in again.',
      passwordHint: 'Minimum 8 characters, maximum 72 UTF-8 bytes.',
    },
    orders: {
      myOrdersTitle: 'My Orders',
      myOrdersSubtitle: 'Track your active orders and review historical receipts.',
      orderDetails: 'Order Details',
      orderId: 'Order ID',
      createdAt: 'Created At',
      orderType: 'Order Type',
      deliveryAddress: 'Delivery Address',
      items: 'Ordered Items',
      cancelOrder: 'Cancel Order',
      cancelConfirmTitle: 'Cancel this order?',
      cancelConfirmBody: 'Once a Pending order is cancelled, it cannot be restored.',
      trackTitle: 'Order Tracking',
      cancelledNotice: 'This order has been cancelled.',
      noOrders: 'No orders yet',
      noOrdersDesc: 'Place your first order from the menu to track it here.',
      livePollingActive: 'Active order — status refreshes automatically',
      historicalNote: 'All displayed prices are immutable historical snapshots captured at order time.',
      status: {
        Pending: 'Pending',
        Confirmed: 'Confirmed',
        Preparing: 'Preparing',
        Ready: 'Ready',
        Completed: 'Completed',
        Cancelled: 'Cancelled',
      },
      types: {
        DineIn: 'Dine-In',
        Takeaway: 'Takeaway',
        Delivery: 'Delivery',
      },
    },
    profile: {
      title: 'My Profile',
      subtitle: 'Verified account details retrieved from the QuickBite backend.',
      role: 'Role',
      status: 'Account Status',
      active: 'Active',
      inactive: 'Inactive',
      memberSince: 'Member Since',
      viewOrders: 'View My Orders',
    },
    admin: {
      dashboard: 'Dashboard',
      orders: 'Orders',
      categories: 'Categories',
      products: 'Products',
      ingredients: 'Ingredients',
      reports: 'Sales Reports',
      account: 'Account Info',
      backToStore: 'Back to Storefront',
      totalOrders: 'Total Orders',
      completedOrders: 'Completed',
      activeOrders: 'Active Orders',
      cancelledOrders: 'Cancelled',
      totalRevenue: 'Total Revenue',
      averageOrder: 'Average Order',
      statusDistribution: 'Order Status Distribution',
      topProducts: 'Top 5 Best-Selling Products',
      recentOrders: 'Recent Orders',
      exportCsv: 'Export CSV',
      fromDate: 'From Date',
      toDate: 'To Date',
      applyFilter: 'Apply',
      resetFilter: 'Reset',
      create: 'Create New',
      edit: 'Edit',
      save: 'Save',
      cancel: 'Cancel',
      activate: 'Activate',
      deactivate: 'Deactivate',
      configureIngredients: 'Ingredients',
    },
    common: {
      loading: 'Loading...',
      retry: 'Try Again',
      confirm: 'Confirm',
      cancel: 'Cancel',
      close: 'Close',
      previous: 'Previous',
      next: 'Next',
      page: 'Page',
      of: 'of',
      errorTitle: 'Something went wrong',
      notFoundTitle: 'Page Not Found',
      notFoundDesc: 'The page you are looking for does not exist.',
      forbiddenTitle: 'Access Denied',
      forbiddenDesc: 'You do not have permission to access this area.',
      goHome: 'Return Home',
      footerTagline: 'Fresh ingredients, transparent pricing, fast service.',
      rightsReserved: 'All rights reserved.',
    },
  },
  tr: {
    nav: {
      home: 'Ana Sayfa',
      menu: 'Menü',
      orders: 'Siparişlerim',
      about: 'Hakkımızda',
      cart: 'Sepet',
      login: 'Giriş Yap',
      register: 'Kayıt Ol',
      profile: 'Profilim',
      adminPanel: 'Yönetim Paneli',
      logout: 'Çıkış',
    },
    hero: {
      badge: 'Taze Hazırlanır · Sunucu Doğrulamalı Fiyat',
      title: 'Tadını kendin yarat.',
      subtitle:
        'Her burgeri kat kat kendi zevkine göre özelleştir, 30 AZN üzeri otomatik indirimlerden yararlan ve siparişini canlı takip et.',
      orderNow: 'Hemen Sipariş Ver',
      viewMenu: 'Menüyü Gör',
      discountPill1: '30 AZN+ → %10 indirim',
      discountPill2: '50 AZN+ → %15 indirim',
      freeDeliveryPill: '50 AZN+ → Ücretsiz teslimat',
    },
    home: {
      categoriesTitle: 'Popüler Kategoriler',
      categoriesSubtitle: 'Izgara burgerlerden tatlılara kadar tüm aktif menü kategorileri.',
      featuredTitle: 'Öne Çıkan Menü Ürünleri',
      featuredSubtitle: 'QuickBite mutfağından şu an siparişe açık taze lezzetler.',
      viewAllMenu: 'Tüm Menüyü Gör',
      howItWorksTitle: 'Sipariş Nasıl İşler?',
      step1Title: '1. Seç ve Özelleştir',
      step1Desc: 'Sevdiğin burgeri seç, isteğe bağlı malzemeleri çıkar veya ekstra kat ekle.',
      step2Title: '2. Otomatik İndirim Kazan',
      step2Desc: 'Sepet tutarına göre %10 veya %15 indirim ve ücretsiz teslimat otomatik uygulanır.',
      step3Title: '3. Canlı Takip Et',
      step3Desc: 'Siparişinin durumunu Beklemede aşamasından Tamamlandı aşamasına kadar izle.',
      builderTitle: 'Burgerini Kendin Tasarla',
      builderDesc:
        'Soğan çıkar (-0.20 AZN), ekstra cheddar ekle (+1.00 AZN) — zorunlu katmanlar korunur, fiyat sunucuda net hesaplanır.',
      builderCta: 'Özelleştirmeye Başla',
      offersTitle: 'Otomatik İndirim ve Teslimat Kuralları',
      offer1Title: '%10 Otomatik İndirim',
      offer1Desc: '30.00 AZN – 49.99 AZN arası tüm siparişlerde otomatik uygulanır.',
      offer2Title: '%15 Otomatik İndirim',
      offer2Desc: '50.00 AZN ve üzeri tüm siparişlerde en yüksek indirim devreye girer.',
      offer3Title: 'Ücretsiz Teslimat',
      offer3Desc: 'İndirim öncesi tutar 50.00 AZN ve üzerindeyse teslimat 0.00 AZN (altında 2.50 AZN).',
      benefitsTitle: 'Neden QuickBite?',
      benefit1Title: 'Şeffaf Sunucu Fiyatlandırması',
      benefit1Desc: 'Her malzeme, indirim ve teslimat ücreti onay öncesi sunucu tarafından hesaplanır.',
      benefit2Title: 'Korunan Sipariş Geçmişi',
      benefit2Desc: 'Verilen siparişlerin fiyatları ve içerikleri tarihsel kayıt olarak değişmeden saklanır.',
      benefit3Title: 'Üç Teslimat Seçeneği',
      benefit3Desc: 'Restoranda, Gel-Al veya Adrese Teslimat ile esnek sipariş deneyimi.',
      ctaTitle: 'Açlık beklemez — siparişini hemen oluştur',
      ctaDesc: 'Menüyü keşfet, malzemelerini seç ve saniyeler içinde sipariş ver.',
      ctaButton: 'Menüye Git',
    },
    menu: {
      title: 'QuickBite Menüsü',
      subtitle: 'Tüm aktif ve siparişe hazır ürünler. Ara, kategoriye göre filtrele ve özelleştir.',
      searchPlaceholder: 'Ürün ara (örn. Cheeseburger, Fries)...',
      allCategories: 'Tümü',
      details: 'Detaylar',
      customize: 'Özelleştir',
      addToCart: 'Sepete Ekle',
      emptyTitle: 'Uygun ürün bulunamadı',
      emptyDesc: 'Arama kelimesini veya seçili kategoriyi değiştirip tekrar deneyin.',
      retry: 'Tekrar Dene',
    },
    product: {
      backToMenu: 'Menüye Dön',
      basePrice: 'Taban Fiyat',
      standardIngredients: 'Standart Malzemeler',
      requiredIngredients: 'Zorunlu (Çıkarılamaz)',
      removableIngredients: 'Çıkarılabilir',
      addableIngredients: 'Eklenebilir',
      requiredLock: 'Zorunlu',
      removedTag: 'Çıkarıldı',
      addedTag: 'Eklendi',
      quantity: 'Adet',
      summaryTitle: 'Fiyat Özeti',
      removals: 'Çıkarma İndirimleri',
      additions: 'Ekstra Malzemeler',
      unitPrice: 'Birim Fiyat',
      estimatedTotal: 'Tahmini Satır Toplamı',
      serverVerified: 'Sunucu tarafından doğrulanan fiyat',
      loginForServerPrice: 'Canlı sunucu doğrulaması için müşteri girişi yapın',
      addToCart: 'Sepete Ekle',
      updateCartItem: 'Sepeti Güncelle',
      addedSuccess: 'Ürün sepete eklendi',
    },
    cart: {
      title: 'Sepetiniz',
      emptyTitle: 'Sepetiniz boş',
      emptyDesc: 'Menüden sevdiğiniz ürünleri seçip özelleştirebilirsiniz.',
      browseMenu: 'Menüye Göz At',
      clearCart: 'Sepeti Temizle',
      edit: 'Düzenle',
      remove: 'Sil',
      subtotal: 'Ara Toplam',
      discount: 'Otomatik İndirim',
      deliveryFee: 'Teslimat Ücreti',
      free: 'Ücretsiz',
      total: 'Genel Toplam',
      proceedToCheckout: 'Siparişi Tamamla',
      viewFullCart: 'Tam Sepet Sayfası',
      estimateNote: 'Kesin toplam tutar sipariş sırasında sunucu tarafından yeniden doğrulanır.',
    },
    checkout: {
      title: 'Sipariş Onayı',
      subtitle: 'Teslimat türünü seçin, sunucuda hesaplanan toplamı kontrol edin ve onaylayın.',
      orderTypeLabel: 'Teslimat Türü',
      deliveryAddressLabel: 'Teslimat Adresi',
      deliveryAddressPlaceholder: 'Örn: 28 May Caddesi 14, Bakü',
      summaryTitle: 'Sunucu Hesaplı Özet',
      demoNoticeTitle: 'Online Ödemesiz Demo Sipariş Sistemi',
      demoNoticeBody: 'Bu uygulama akademik gösterim platformudur — gerçek kart veya online ödeme alınmaz.',
      placeOrder: 'Siparişi Onayla',
      placingOrder: 'Sipariş Gönderiliyor...',
      serverPreviewActive: 'Canlı sunucu önizlemesi aktif',
      priceChangeWarning: 'Bazı ürün fiyatları veya uygunluğu değişti. Güncel sunucu tutarları gösteriliyor.',
      orderSuccess: 'Siparişiniz başarıyla oluşturuldu!',
    },
    auth: {
      loginTitle: 'Tekrar hoş geldiniz',
      loginSubtitle: 'Sipariş vermek veya yönetim paneline erişmek için giriş yapın.',
      registerTitle: 'Yeni Müşteri Hesabı',
      registerSubtitle: 'Saniyeler içinde kayıt olun ve burgerinizi tasarlayın.',
      fullName: 'Ad Soyad',
      email: 'E-posta Adresi',
      password: 'Şifre',
      confirmPassword: 'Şifre Tekrarı',
      signIn: 'Giriş Yap',
      signingIn: 'Giriş Yapılıyor...',
      createAccount: 'Kayıt Ol',
      creatingAccount: 'Hesap Oluşturuluyor...',
      noAccount: 'Hesabınız yok mu?',
      haveAccount: 'Zaten hesabınız var mı?',
      sessionNotice: 'Güvenlik gereği JWT token yalnızca bellekte tutulur — sayfa yenilendiğinde tekrar giriş gerekir.',
      sessionExpiredBanner: 'Oturumunuz sona erdi. Devam etmek için tekrar giriş yapın.',
      passwordHint: 'En az 8 karakter, en fazla 72 UTF-8 bayt.',
    },
    orders: {
      myOrdersTitle: 'Siparişlerim',
      myOrdersSubtitle: 'Aktif ve geçmiş tüm siparişlerinizin durumu ve detayları.',
      orderDetails: 'Sipariş Detayları',
      orderId: 'Sipariş No',
      createdAt: 'Oluşturulma Tarihi',
      orderType: 'Sipariş Türü',
      deliveryAddress: 'Teslimat Adresi',
      items: 'Sipariş Ürünleri',
      cancelOrder: 'Siparişi İptal Et',
      cancelConfirmTitle: 'Siparişi iptal etmek istiyor musunuz?',
      cancelConfirmBody: 'Beklemedeki sipariş iptal edildikten sonra geri alınamaz.',
      trackTitle: 'Sipariş Takibi',
      cancelledNotice: 'Bu sipariş iptal edildi.',
      noOrders: 'Henüz siparişiniz yok',
      noOrdersDesc: 'Menüden ilk siparişinizi oluşturun ve burada canlı izleyin.',
      livePollingActive: 'Aktif sipariş — durum otomatik güncellenir',
      historicalNote: 'Tüm fiyatlar sipariş anının değişmez tarihsel kayıtlarıdır.',
      status: {
        Pending: 'Beklemede',
        Confirmed: 'Onaylandı',
        Preparing: 'Hazırlanıyor',
        Ready: 'Hazır',
        Completed: 'Tamamlandı',
        Cancelled: 'İptal Edildi',
      },
      types: {
        DineIn: 'Restoranda',
        Takeaway: 'Gel-Al',
        Delivery: 'Teslimat',
      },
    },
    profile: {
      title: 'Profil Bilgilerim',
      subtitle: 'QuickBite sunucusundan alınan doğrulanmış hesap bilgileriniz.',
      role: 'Rol',
      status: 'Hesap Durumu',
      active: 'Aktif',
      inactive: 'Pasif',
      memberSince: 'Kayıt Tarihi',
      viewOrders: 'Siparişlerimi Gör',
    },
    admin: {
      dashboard: 'Kontrol Paneli',
      orders: 'Siparişler',
      categories: 'Kategoriler',
      products: 'Ürünler',
      ingredients: 'Malzemeler',
      reports: 'Satış Raporları',
      account: 'Hesap Bilgisi',
      backToStore: 'Müşteri Vitrinine Dön',
      totalOrders: 'Toplam Sipariş',
      completedOrders: 'Tamamlanan',
      activeOrders: 'Aktif Siparişler',
      cancelledOrders: 'İptal Edilen',
      totalRevenue: 'Toplam Gelir',
      averageOrder: 'Ortalama Sipariş',
      statusDistribution: 'Sipariş Durum Dağılımı',
      topProducts: 'En Çok Satan 5 Ürün',
      recentOrders: 'Son Siparişler',
      exportCsv: 'CSV İndir',
      fromDate: 'Başlangıç Tarihi',
      toDate: 'Bitiş Tarihi',
      applyFilter: 'Uygula',
      resetFilter: 'Sıfırla',
      create: 'Yeni Ekle',
      edit: 'Düzenle',
      save: 'Kaydet',
      cancel: 'Vazgeç',
      activate: 'Aktifleştir',
      deactivate: 'Pasifleştir',
      configureIngredients: 'Malzemeler',
    },
    common: {
      loading: 'Yükleniyor...',
      retry: 'Tekrar Dene',
      confirm: 'Onayla',
      cancel: 'İptal',
      close: 'Kapat',
      previous: 'Önceki',
      next: 'Sonraki',
      page: 'Sayfa',
      of: '/',
      errorTitle: 'Veri yüklenirken bir hata oluştu',
      notFoundTitle: 'Sayfa Bulunamadı',
      notFoundDesc: 'Aradığınız sayfa mevcut değil veya taşınmış.',
      forbiddenTitle: 'Erişim Reddedildi',
      forbiddenDesc: 'Bu alana erişmek için yetkiniz bulunmuyor.',
      goHome: 'Ana Sayfaya Dön',
      footerTagline: 'Taze malzemeler, şeffaf fiyatlar, hızlı servis.',
      rightsReserved: 'Tüm hakları saklıdır.',
    },
  },
};
