export interface User {
  uuid: string,
  name?: string,
  userName: string,
  email: string,
  role: RolesType,
  status: Statustype,
  verified: boolean 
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