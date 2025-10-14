export interface DashboardResponseInterface {
  totalMenuItem: number,
  availableMenuItems: number,
  topRatedMenuItems: TopRatedMenuItemInterface[]
}

export interface TopRatedMenuItemInterface {
  name: string,
  averageRating: number
}