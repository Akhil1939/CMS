import { ConfirmDialogConfig } from "../../../shared/models/confirm-dialog-config.interface";

export const DELETETABLECONFIG: ConfirmDialogConfig = {
  title: 'Delete Table',
  text: 'Are you sure you want to delete this table?',
  icon: "warning",
  confirmButtonText: 'Yes, delete it!',
  cancelButtonText: 'No, keep it',
  showCancelButton: true
}