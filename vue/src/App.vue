<!-- Main Application Template. 
     Note that you have classes from bootstrap available to you.
     See https://getbootstrap.com/docs/4.5/getting-started/introduction/ for reference on bootstrap -->
<template>
  <div id="app" > <!-- If you start to get random styling you don't like, remove container from this div -->  
    <nav-bar />
    <router-view />
  </div>
</template>

<script>
import NavBar from './components/NavBar.vue';

export default {
  components : {
    NavBar,
  
  }
}
</script>

<!-- Application-Wide Styles go here. 
     Any valid CSS or SCSS is allowable here. See https://sass-lang.com/documentation/style-rules for info on SCSS -->
<style lang="scss">

.vsc-initialized{
  background: rgb(132, 128, 136);
  height: 100%;
  // height: 100vh;
  overflow: auto;
  
}

#app {
  background-color:#87CEEB;
  height: 100vh;
  width: 100vw;
  overflow: auto;
}

.form-container {
  max-width: 500px;
  margin: auto;
  background: #87CEEB;
  padding: 10px;
  text-align: center;
}

.card {
  box-shadow: 5px 5px 10px 2px rgba(0,0,0,.8);
  background: black;
  display: flex;
  justify-content: space-between;
  margin: 20px 20px 20px 0px;
  border-radius: 10px;
  border-color: black;
  border: 40px 40px 40px 40px;
  border-width: 10px;
  height: 300px;
  max-width: max-content;
  background-color: rgb(126, 29, 121);
  text-align: center;
  flex-grow: 1;
  min-width: 200px;
  display: grid;
  grid-template-areas: 
  "name name"
  "middle middle"
  "view edit";
}
  .btn {
  color: white;
  background-color: black;
  margin: 1em;
  text-align: center;
  align-items: center;
}

.form-btn{
    width: 80px;
  }

.card-btn{
  width: 110px;
}


@import './styles/colors.scss';

// Import the bootstrap styles. If you want to override Bootstrap colors, it needs to happen above this line
@import '../node_modules/bootstrap/scss/bootstrap';

// Your custom styles go below this point
</style>