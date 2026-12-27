export interface ContentModel {
  Title: string;
  Description: string;
  Year: number;
  ContentType: ContentType;
  Status: boolean,
  IsMembersOnly: boolean;
  YoutubeLink: string | null;
  ExistingGenreIds: number[];
  NewGenres: string[];
}

export enum ContentType {
  movies,
  tvshows
}