export const API_ENDPOINT_CONSTANTS = {
  AUTHENTICATION: {
    LOGOUT: '/api/authentication/logout',
    LOGIN: '/api/authentication/login',
    REGISTER: '/api/authentication/register',
    REFRESHTOKEN: '/api/authentication/refresh-token'
  },
  USERMENU: {
    GET: '/api/usermenu'
  },
  RATING: {
    POST: '/api/rating'
  },
  CUSTOMER_ORDER: {
    POST: '/api/customerorder',
    CHECK_OTP: '/api/customerorder/check-otp'
  },
  ORDER: {
    ORDER_BY_TABLE: '/api/order/order-by-table',
    POST: '/api/order',
    ORDER_BY_ORDER_ID: '/api/order/order-by-orderid',
    GET_BILL_EMAIL: '/api/order/get-bill-email',
    MARK_AS_PAID: '/api/order/mark-as-paid'
  },
  USER_TABLE: {
    GET: '/api/usertable',
    POST: '/api/usertable',
    AVAILABLE_SLOTS: '/api/usertable/available-slots'
  },
  DASHBOARD: {
    GET: '/api/dashboard'
  },
  MENU: {
    GET: '/api/menu',
    DELETE: '/api/menu',
    DELETE_MENU_ITEM: '/api/menu/menuitem',
    IS_ACTIVE: '/api/menu/isActive',
    PATCH: '/api/menu',
    POST: '/api/menu',
    MENU_LIST: '/api/menu/menuList',
    PATCH_MENU_ITEM: '/api/menu/menuItem',
    POST_MENU_ITEM: '/api/menu/menuItem',
    EXPORT_MENU_ITEMS: '/api/menu/exportMenuItems',
    EXPORT_MENU_ITEMS_PDF: '/api/menu/exportMenuItemsPdf'
  },
  TABLE: {
    GET: '/api/table',
    POST: '/api/table',
    PATCH: '/api/table',
    DELETE: '/api/table',
  }
}
