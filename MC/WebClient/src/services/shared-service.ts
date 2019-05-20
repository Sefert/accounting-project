export class SharedService<TEntity> {
  obj: TEntity;
  constructor(obj: TEntity) {
    this.obj= obj;
  }
}
