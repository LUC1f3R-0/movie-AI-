import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ContentFormDialog } from './content-form-dialog';

describe('ContentFormDialog', () => {
  let component: ContentFormDialog;
  let fixture: ComponentFixture<ContentFormDialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ContentFormDialog],
    }).compileComponents();

    fixture = TestBed.createComponent(ContentFormDialog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
