export interface User {
  userUuid: string;
  name: string | null;
  email: string;
  role: RolesType;
  status: Statustype;
  isVerified: boolean;
}
  
export enum RolesType{
    Admin,
    Member
}

export enum Statustype{
  Active,
  Deactivate,
  Delete
}