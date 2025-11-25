export interface DashboardResponseInterface {
  totalMenuItem: number,
  availableMenuItems: number,
  topRatedMenuItems: TopRatedMenuItemInterface[],
  bookedTableDatas: BookedTableData[],
  totalOrder: number,
  totalRevenue: number
}

export interface TopRatedMenuItemInterface {
  name: string,
  averageRating: number
}

export interface BookedTableData {
  tableName: string,
  startTime: string,
  endTime: string,
  customerName: string,
  phoneNo: string
}