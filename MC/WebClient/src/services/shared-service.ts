export class SharedService<TEntity> {
  private obj: TEntity[] = [];
  constructor() {
    //this.obj= obj;
  }
  
  setEntity(obj: TEntity[]){
    this.obj= obj;
  }
  getEntity(){
    return this.obj
  }
}
