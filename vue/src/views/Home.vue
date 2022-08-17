<template>
  <div class="home">
    <h1>Welcome to QuizIt!</h1>
    <!-- <p>Welcome to QuizProduct!</p> -->
    <deck-list v-if="$store.state.token" />
    <div class="head" v-if="!$store.state.token">
      <h2 class="header">
        Welcome to QuizIt, a fun flashcard app that is designed for everyone,
        from children in elementary school, to adults studying in college!
      </h2>
    </div>
  </div>
</template>

<script>
import DeckList from "../components/DeckList.vue";
export default {
  name: "home",
  components: {
    DeckList,
  },
  // methods: {
  //   goToAddDeck(){
  //     this.$router.push({ name: "addDeck"});
  //   }
  // }
};
</script>
<style>
.home {
  padding: 2rem 4rem;
  height: 100vh;
  width: 100vw;
  background-image: url("../../public/home_background.jpg");
}

.home > h1 {
  display: flex;
  justify-content: center;
  margin-bottom: 4rem;
  font-family: "DynaPuff";
}

.container > .class > h1 {
  background: black;
  margin-bottom: 10px;
}
.head {
  
}
</style>
