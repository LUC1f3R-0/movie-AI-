export interface User {
  userUuid: string;
  name: string | null;
  email: string;
  role: RolesType;
  status: Statustype;
  isVerified: boolean;
}
  
export enum RolesType {
  Admin = 'Admin',
  Member = 'Member'
}

export enum Statustype {
  Active = 'Active',
  Deactivate = 'Deactivate',
  Delete = 'Delete'
}