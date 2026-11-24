import { describe, expect, it } from 'vitest';
import { BeansService } from './beans-service';
import { beforeEach } from 'node:test';
import { BackendApiClient } from '../../generated/backend-api';

describe('BeansService', () => {
  var backend: BackendApiClient;

  beforeEach(
    () => {
        backend = new BackendApiClient();
    }
  );
  it('can be instantiated', () => {
    expect(new BeansService(backend)).toBeInstanceOf(BeansService);
  });
});
