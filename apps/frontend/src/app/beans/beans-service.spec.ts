import { describe, expect, it } from 'vitest';
import { BeansService } from './beans-service';

describe('BeansService', () => {
  it('can be instantiated', () => {
    expect(new BeansService()).toBeInstanceOf(BeansService);
  });
});