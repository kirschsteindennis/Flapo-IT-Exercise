import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BeerImagesGridComponent } from './beer-images-grid.component';

describe('BeerImagesGridComponent', () => {
  let component: BeerImagesGridComponent;
  let fixture: ComponentFixture<BeerImagesGridComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BeerImagesGridComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BeerImagesGridComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
