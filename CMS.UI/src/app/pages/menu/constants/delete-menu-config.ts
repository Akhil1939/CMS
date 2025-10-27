import { ConfirmDialogConfig } from "../../../shared/models/confirm-dialog-config.interface";

export const DELETEMENUCONFIG: ConfirmDialogConfig = {
  title: 'Delete Menu',
  text: 'Are you sure you want to delete this menu?',
  icon: "warning",
  confirmButtonText: 'Yes, delete it!',
  cancelButtonText: 'No, keep it',
  showCancelButton: true
}

export const DELETEMENUITEMCONFIG: ConfirmDialogConfig = {
  title: 'Delete Menu Item',
  text: 'Are you sure you want to delete this menu item?',
  icon: "warning",
  confirmButtonText: 'Yes, delete it!',
  cancelButtonText: 'No, keep it',
  showCancelButton: true
}